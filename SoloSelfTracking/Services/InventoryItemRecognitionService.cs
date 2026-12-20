using OpenCvSharp;
using SoloSelfTracking.Interfaces;
using SoloSelfTracking.Models.Inventory;

namespace SoloSelfTracking.Services;

public class InventoryItemRecognitionService :
    IInventoryItemRecognitionService,
    IDisposable
{
    // Native size of one cell in the reference artwork.
    private const int ReferenceCellSize = 78;

    // All templates and screenshots are normalized to this size.
    private const int TemplateSize = 64;

    private readonly string _webRootPath;
    private readonly ILogger<InventoryItemRecognitionService> _logger;

    private readonly Lazy<List<ItemReference>> _references;

    public int ReferenceCount => _references.Value.Count;

    public InventoryItemRecognitionService(
        IWebHostEnvironment environment,
        ILogger<InventoryItemRecognitionService> logger)
    {
        _webRootPath = environment.WebRootPath;
        _logger = logger;

        _references = new Lazy<List<ItemReference>>(
            LoadReferences,
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public List<InventoryItemMatch> Recognize(
        Mat slot,
        InventoryScanProfile profile)
    {
        if (slot.Empty())
            return [];

        using var normalized = new Mat();

        Cv2.Resize(
            slot,
            normalized,
            new Size(TemplateSize, TemplateSize),
            interpolation: InterpolationFlags.Linear);

        int tolerance = Math.Clamp(
    profile.ItemRecognitionPixelTolerance,
    0,
    16);

        using var searchRegion = new Mat();

        Cv2.CopyMakeBorder(
            normalized,
            searchRegion,
            tolerance,
            tolerance,
            tolerance,
            tolerance,
            BorderTypes.Replicate);

        using var matchResult = new Mat();

        var countRect = GetCountCropRect(profile);

        var matches = new List<InventoryItemMatch>();

        foreach (var reference in _references.Value)
        {
            using var mask = reference.Mask.Clone();

            // Ignore the region containing stack-count text.
            if (countRect.Width > 0 && countRect.Height > 0)
            {
                using var countRegion = new Mat(mask, countRect);
                countRegion.SetTo(Scalar.All(0));
            }

            // Skip templates with insufficient visible artwork.
            if (Cv2.CountNonZero(mask) < TemplateSize * TemplateSize * 0.05)
                continue;

            Cv2.MatchTemplate(
                searchRegion,
                reference.Template,
                matchResult,
                TemplateMatchModes.CCorrNormed,
                mask);

            Cv2.MinMaxLoc(
                matchResult,
                out _,
                out double similarity,
                out _,
                out _);

            if (!double.IsFinite(similarity))
                continue;

            matches.Add(new InventoryItemMatch
            {
                Name = reference.Name,
                Category = reference.Category,
                ImagePath = reference.ImagePath,
                WidthInCells = reference.WidthInCells,
                HeightInCells = reference.HeightInCells,
                Similarity = Math.Clamp(similarity, 0, 1)
            });
        }

        return matches
            .OrderByDescending(x => x.Similarity)
            .Take(Math.Max(2, profile.MaximumRecognitionCandidates))
            .ToList();
    }

    private List<ItemReference> LoadReferences()
    {
        var references = new List<ItemReference>();

        string root = Path.Combine(
            _webRootPath,
            "img",
            "item");

        if (!Directory.Exists(root))
        {
            throw new DirectoryNotFoundException(
                $"Item image directory not found: {root}");
        }

        var files = Directory
            .EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Where(IsSupportedImage);

        foreach (string file in files)
        {
            try
            {
                var reference = CreateReference(file, root);

                if (reference != null)
                    references.Add(reference);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(
                    exception,
                    "Failed to load item reference: {File}",
                    file);
            }
        }

        _logger.LogInformation(
            "Loaded {Count} inventory item references.",
            references.Count);

        return references;
    }

    private ItemReference? CreateReference(
        string file,
        string root)
    {
        // Unchanged preserves the alpha channel.
        using var source = Cv2.ImDecode(
            File.ReadAllBytes(file),
            ImreadModes.Unchanged);

        if (source.Empty())
            return null;

        if (source.Channels() is not (1 or 3 or 4))
            return null;

        int widthInCells = Math.Max(
            1,
            (int)Math.Round(
                source.Width / (double)ReferenceCellSize));

        int heightInCells = Math.Max(
            1,
            (int)Math.Round(
                source.Height / (double)ReferenceCellSize));

        int cropWidth = Math.Max(
            1,
            source.Width / widthInCells);

        int cropHeight = Math.Max(
            1,
            source.Height / heightInCells);

        // Extract only the top-left inventory cell.
        var cropRect = new OpenCvSharp.Rect(
            0,
            0,
            cropWidth,
            cropHeight);

        using var crop = new Mat(source, cropRect);

        using var color = new Mat();
        using var alpha = new Mat();

        switch (crop.Channels())
        {
            case 4:
                Cv2.CvtColor(
                    crop,
                    color,
                    ColorConversionCodes.BGRA2BGR);

                Cv2.ExtractChannel(crop, alpha, 3);
                break;

            case 3:
                crop.CopyTo(color);

                using (var opaque = new Mat(
                    crop.Rows,
                    crop.Cols,
                    MatType.CV_8UC1,
                    Scalar.All(255)))
                {
                    opaque.CopyTo(alpha);
                }

                break;

            case 1:
                Cv2.CvtColor(
                    crop,
                    color,
                    ColorConversionCodes.GRAY2BGR);

                using (var opaque = new Mat(
                    crop.Rows,
                    crop.Cols,
                    MatType.CV_8UC1,
                    Scalar.All(255)))
                {
                    opaque.CopyTo(alpha);
                }

                break;

            default:
                return null;
        }

        using var template = new Mat();
        using var mask = new Mat();

        Cv2.Resize(
            color,
            template,
            new Size(TemplateSize, TemplateSize),
            interpolation: InterpolationFlags.Linear);

        Cv2.Resize(
            alpha,
            mask,
            new Size(TemplateSize, TemplateSize),
            interpolation: InterpolationFlags.Nearest);

        // Exclude transparent and mostly transparent pixels.
        Cv2.Threshold(
            mask,
            mask,
            128,
            255,
            ThresholdTypes.Binary);

        if (Cv2.CountNonZero(mask) == 0)
            return null;

        string relativePath = Path.GetRelativePath(root, file);

        string category = relativePath
            .Split(Path.DirectorySeparatorChar)
            .FirstOrDefault() ?? string.Empty;

        string imagePath = Path
            .GetRelativePath(_webRootPath, file)
            .Replace('\\', '/');

        return new ItemReference
        {
            Name = Path.GetFileNameWithoutExtension(file),
            Category = category,
            ImagePath = imagePath,

            WidthInCells = widthInCells,
            HeightInCells = heightInCells,

            Template = template.Clone(),
            Mask = mask.Clone()
        };
    }

    private static OpenCvSharp.Rect GetCountCropRect(
        InventoryScanProfile profile)
    {
        int x = Math.Clamp(
            (int)Math.Floor(profile.CountCropX * TemplateSize),
            0,
            TemplateSize);

        int y = Math.Clamp(
            (int)Math.Floor(profile.CountCropY * TemplateSize),
            0,
            TemplateSize);

        int right = Math.Clamp(
            (int)Math.Ceiling(
                (profile.CountCropX + profile.CountCropWidth)
                * TemplateSize),
            x,
            TemplateSize);

        int bottom = Math.Clamp(
            (int)Math.Ceiling(
                (profile.CountCropY + profile.CountCropHeight)
                * TemplateSize),
            y,
            TemplateSize);

        return new OpenCvSharp.Rect(
            x,
            y,
            right - x,
            bottom - y);
    }

    private static bool IsSupportedImage(string path)
    {
        string extension = Path.GetExtension(path);

        return extension.Equals(
                   ".png",
                   StringComparison.OrdinalIgnoreCase)
               || extension.Equals(
                   ".webp",
                   StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        if (!_references.IsValueCreated)
            return;

        foreach (var reference in _references.Value)
            reference.Dispose();
    }

    private sealed class ItemReference : IDisposable
    {
        public string Name { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public string ImagePath { get; init; } = string.Empty;

        public int WidthInCells { get; init; }
        public int HeightInCells { get; init; }

        public required Mat Template { get; init; }
        public required Mat Mask { get; init; }

        public void Dispose()
        {
            Template.Dispose();
            Mask.Dispose();
        }
    }
}