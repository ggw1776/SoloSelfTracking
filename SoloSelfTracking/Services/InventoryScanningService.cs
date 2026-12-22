
using System.Text.RegularExpressions;
using OpenCvSharp;
using TesseractOCR;
using TesseractOCR.Enums;
using TesseractOCR.Pix;
using SoloSelfTracking.Interfaces;
using SoloSelfTracking.Models.Inventory;

namespace SoloSelfTracking.Services;

public class InventoryScanningService : IInventoryScanningService
{
    private readonly string _tessdataPath;

    private readonly IInventoryItemRecognitionService
        _itemRecognitionService;

    public InventoryScanningService(
        IInventoryItemRecognitionService itemRecognitionService)
    {
        _itemRecognitionService = itemRecognitionService;

        _tessdataPath = Path.Combine(
            AppContext.BaseDirectory,
            "tessdata");

        if (!Directory.Exists(_tessdataPath))
        {
            throw new DirectoryNotFoundException(
                $"Tesseract language data was not found: {_tessdataPath}");
        }
    }

    public async Task<InventoryScanResult> ScanAsync(
        Stream image,
        InventoryScanProfile profile,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(profile);

        using var memory = new MemoryStream();

        await image.CopyToAsync(memory, cancellationToken);

        var imageBytes = memory.ToArray();

        return await Task.Run(
            () => Scan(imageBytes, profile),
            cancellationToken);
    }

    private InventoryScanResult Scan(
    byte[] imageBytes,
    InventoryScanProfile profile)
    {

        ValidateProfile(profile);

        using var image = Cv2.ImDecode(
            imageBytes,
            ImreadModes.Color);

        if (image.Empty())
        {
            throw new InvalidOperationException(
                "Unable to decode the supplied inventory image.");
        }

        if (profile.AutoDetectGrid)
        {
            var grid = InventoryGridDetector.Detect(
                image,
                profile);

            profile = profile.ScaleToImage(
                image.Width,
                image.Height);

            profile.GridX = grid.X;
            profile.GridY = grid.Y;
            profile.GridWidth = grid.Width;
            profile.GridHeight = grid.Height;
        }
        else
        {
            profile = profile.ScaleToImage(
                image.Width,
                image.Height);
        }

        ValidateProfile(profile);
        ValidateImageBounds(image, profile);

        using var engine = new Engine(
            _tessdataPath,
            Language.English,
            EngineMode.LstmOnly);

        var result = new InventoryScanResult
        {
            ImageWidth = image.Width,
            ImageHeight = image.Height,

            Rows = profile.Rows,
            Columns = profile.Columns,

            GridX = profile.GridX,
            GridY = profile.GridY,

            GridWidth = profile.GridWidth,
            GridHeight = profile.GridHeight
        };

        double slotWidth = (double)profile.GridWidth / profile.Columns;
        double slotHeight = (double)profile.GridHeight / profile.Rows;

        // First pass: determine occupancy for every cell.
        for (int row = 0; row < profile.Rows; row++)
        {
            for (int column = 0; column < profile.Columns; column++)
            {
                int x = profile.GridX +
                    (int)Math.Round(column * slotWidth);

                int y = profile.GridY +
                    (int)Math.Round(row * slotHeight);

                int right = profile.GridX +
                    (int)Math.Round((column + 1) * slotWidth);

                int bottom = profile.GridY +
                    (int)Math.Round((row + 1) * slotHeight);

                int width = right - x;
                int height = bottom - y;

                var rect = new OpenCvSharp.Rect(x, y, width, height);

                using var slot = new Mat(image, rect);

                double occupancy = CalculateOccupancy(
                    slot,
                    profile.InsetRatio);

                result.Slots.Add(new InventorySlotResult
                {
                    Column = column,
                    Row = row,
                    X = x,
                    Y = y,
                    Width = width,
                    Height = height,
                    IsOccupied = occupancy >= profile.OccupancyThreshold,
                    OccupancyScore = occupancy
                });
            }
        }

        // Second pass: recognize items and reserve their footprints.
        for (int row = 0; row < profile.Rows; row++)
        {
            for (int column = 0; column < profile.Columns; column++)
            {
                var slotResult = GetSlot(result, row, column);

                if (slotResult.IsProcessed || !slotResult.IsOccupied)
                    continue;

                slotResult.IsItemOriginCandidate = true;
                slotResult.IsProcessed = true;

                var rect = new OpenCvSharp.Rect(
                    slotResult.X,
                    slotResult.Y,
                    slotResult.Width,
                    slotResult.Height);

                using var slot = new Mat(image, rect);

                RecognizeItem(slot, slotResult, profile);

                if (slotResult.RecognizedItem is { } item)
                {
                    if (CanReserveFootprint(result, slotResult, item))
                    {
                        ReserveFootprint(result, slotResult, item);
                    }
                    else
                    {
                        // The recognized item cannot physically fit here.
                        slotResult.RecognizedItem = null;
                    }
                }

                // Only perform stack-count OCR on single-cell
                // or unidentified items.
                var recognized = slotResult.RecognizedItem;

                if (recognized == null ||
                    (recognized.WidthInCells == 1 &&
                     recognized.HeightInCells == 1))
                {
                    var (count, confidence) = RecognizeStackCount(
                        slot,
                        profile,
                        engine);

                    if (count.HasValue &&
                        confidence >= profile.MinimumStackCountConfidence)
                    {
                        slotResult.StackCount = count;
                        slotResult.StackCountConfidence = confidence;
                    }
                }
            }
        }

        return result;

        return result;
    }

    private static InventorySlotResult GetSlot(
        InventoryScanResult result,
        int row,
        int column)
    {
        return result.Slots[row * result.Columns + column];
    }

    private static double CalculateOccupancy(
        Mat slot,
        double insetRatio)
    {
        int insetX = (int)(slot.Width * insetRatio);
        int insetY = (int)(slot.Height * insetRatio);

        var innerRect = new OpenCvSharp.Rect(
            insetX,
            insetY,
            slot.Width - insetX * 2,
            slot.Height - insetY * 2);

        using var inner = new Mat(slot, innerRect);
        using var gray = new Mat();
        using var hsv = new Mat();
        using var saturation = new Mat();
        using var edges = new Mat();
        using var saturatedPixels = new Mat();

        Cv2.CvtColor(
            inner,
            gray,
            ColorConversionCodes.BGR2GRAY);

        Cv2.CvtColor(
            inner,
            hsv,
            ColorConversionCodes.BGR2HSV);

        Cv2.ExtractChannel(hsv, saturation, 1);

        Cv2.Canny(gray, edges, 60, 150);

        Cv2.Threshold(
            saturation,
            saturatedPixels,
            45,
            255,
            ThresholdTypes.Binary);

        double edgeDensity =
            Cv2.CountNonZero(edges) /
            (double)(edges.Rows * edges.Cols);

        double saturationRatio =
            Cv2.CountNonZero(saturatedPixels) /
            (double)(saturatedPixels.Rows * saturatedPixels.Cols);

        return edgeDensity * 0.6 + saturationRatio * 0.4;
    }

    private static (int? Count, double Confidence) RecognizeStackCount(
        Mat slot,
        InventoryScanProfile profile,
        Engine engine)
    {
        int x = (int)(slot.Width * profile.CountCropX);
        int y = (int)(slot.Height * profile.CountCropY);

        int width = (int)(slot.Width * profile.CountCropWidth);
        int height = (int)(slot.Height * profile.CountCropHeight);

        var cropRect = new OpenCvSharp.Rect(
            x,
            y,
            Math.Min(width, slot.Width - x),
            Math.Min(height, slot.Height - y));

        using var crop = new Mat(slot, cropRect);
        using var gray = new Mat();
        using var enlarged = new Mat();
        using var bordered = new Mat();

        Cv2.CvtColor(
            crop,
            gray,
            ColorConversionCodes.BGR2GRAY);

        Cv2.Resize(
            gray,
            enlarged,
            new Size(),
            3,
            3,
            InterpolationFlags.Cubic);

        Cv2.CopyMakeBorder(
            enlarged,
            bordered,
            8,
            8,
            8,
            8,
            BorderTypes.Constant,
            new Scalar(0));

        Cv2.ImEncode(
            ".png",
            bordered,
            out byte[] encodedImage);

        using var pix = TesseractOCR.Pix.Image.LoadFromMemory(
            encodedImage);

        using var page = engine.Process(
            pix,
            PageSegMode.SingleWord);

        double confidence = page.MeanConfidence;

        string text = page.Text.Trim();

        var match = Regex.Match(text, @"\d+");

        if (!match.Success)
            return (null, confidence);

        if (!int.TryParse(match.Value, out int count))
            return (null, confidence);

        return (count, confidence);
    }

    private static void ValidateProfile(
        InventoryScanProfile profile)
    {
        if (profile.Rows <= 0 || profile.Columns <= 0)
            throw new ArgumentException(
                "Inventory rows and columns must be greater than zero.");

        if (profile.GridWidth <= 0 || profile.GridHeight <= 0)
            throw new ArgumentException(
                "Inventory grid dimensions must be greater than zero.");

        if (profile.GridX < 0 || profile.GridY < 0)
            throw new ArgumentException(
                "Inventory grid coordinates cannot be negative.");

        if (profile.InsetRatio < 0 || profile.InsetRatio >= 0.5)
            throw new ArgumentException(
                "InsetRatio must be between 0 and 0.5.");

        if (profile.OccupancyThreshold < 0)
            throw new ArgumentException(
                "OccupancyThreshold cannot be negative.");

        if (profile.MinimumStackCountConfidence < 0 ||
            profile.MinimumStackCountConfidence > 1)
            throw new ArgumentException(
                "MinimumStackCountConfidence must be between 0 and 1.");

        if (profile.CountCropX < 0 ||
            profile.CountCropY < 0 ||
            profile.CountCropWidth <= 0 ||
            profile.CountCropHeight <= 0 ||
            profile.CountCropX + profile.CountCropWidth > 1 ||
            profile.CountCropY + profile.CountCropHeight > 1)
        {
            throw new ArgumentException(
                "Stack count crop dimensions must fit inside the inventory slot.");
        }
    }

    private static void ValidateImageBounds(
        Mat image,
        InventoryScanProfile profile)
    {
        if (profile.GridX < 0 ||
            profile.GridY < 0 ||
            profile.GridWidth <= 0 ||
            profile.GridHeight <= 0 ||
            profile.GridX + profile.GridWidth > image.Width ||
            profile.GridY + profile.GridHeight > image.Height)
        {
            throw new ArgumentException(
                $"Inventory grid extends beyond image boundaries. " +
                $"Image: {image.Width}x{image.Height}. " +
                $"Grid: X={profile.GridX}, Y={profile.GridY}, " +
                $"Width={profile.GridWidth}, Height={profile.GridHeight}.");
        }

        double slotWidth =
            profile.GridWidth / (double)profile.Columns;

        double slotHeight =
            profile.GridHeight / (double)profile.Rows;

        if (slotWidth < 2 || slotHeight < 2)
        {
            throw new ArgumentException(
                $"Inventory slots are too small. " +
                $"Slot dimensions: {slotWidth:F2}x{slotHeight:F2}.");
        }
    }

    private void RecognizeItem(
    Mat slot,
    InventorySlotResult slotResult,
    InventoryScanProfile profile)
    {
        if (!profile.EnableItemRecognition)
            return;

        var candidates = _itemRecognitionService.Recognize(
            slot,
            profile);

        slotResult.RecognitionCandidates = candidates
            .Take(profile.MaximumRecognitionCandidates)
            .ToList();

        var best = candidates.FirstOrDefault();

        if (best == null)
            return;

        if (best.Similarity < profile.MinimumItemRecognitionSimilarity)
            return;

        var second = candidates.Skip(1).FirstOrDefault();

        if (second != null)
        {
            double margin = best.Similarity - second.Similarity;

            if (margin < profile.MinimumItemRecognitionMargin)
                return;
        }

        slotResult.RecognizedItem = best;
    }

    private static bool CanReserveFootprint(
    InventoryScanResult result,
    InventorySlotResult origin,
    InventoryItemMatch item)
    {
        if (item.WidthInCells <= 0 || item.HeightInCells <= 0)
            return false;

        // Ensure the item fits inside the inventory.
        if (origin.Column + item.WidthInCells > result.Columns ||
            origin.Row + item.HeightInCells > result.Rows)
        {
            return false;
        }

        for (int y = 0; y < item.HeightInCells; y++)
        {
            for (int x = 0; x < item.WidthInCells; x++)
            {
                var slot = GetSlot(
                    result,
                    origin.Row + y,
                    origin.Column + x);

                // The origin itself has already been processed.
                if (x == 0 && y == 0)
                    continue;

                // Do not allow recognized items to overlap.
                if (slot.IsProcessed)
                    return false;
            }
        }

        return true;
    }

    private static void ReserveFootprint(
    InventoryScanResult result,
    InventorySlotResult origin,
    InventoryItemMatch item)
    {
        for (int y = 0; y < item.HeightInCells; y++)
        {
            for (int x = 0; x < item.WidthInCells; x++)
            {
                var slot = GetSlot(
                    result,
                    origin.Row + y,
                    origin.Column + x);

                bool isOrigin = x == 0 && y == 0;

                slot.IsProcessed = true;
                slot.IsPartOfRecognizedItem = true;

                slot.ItemOriginRow = origin.Row;
                slot.ItemOriginColumn = origin.Column;

                slot.IsItemOriginCandidate = isOrigin;
            }
        }
    }
}
