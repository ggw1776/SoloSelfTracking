
namespace SoloSelfTracking.Models.Inventory;

public class InventoryScanProfile
{
    public int GridX { get; set; }
    public int GridY { get; set; }

    public int GridWidth { get; set; }
    public int GridHeight { get; set; }

    public int Columns { get; set; } = 12;
    public int Rows { get; set; } = 5;

    public double InsetRatio { get; set; } = 0.10;

    public double OccupancyThreshold { get; set; } = 0.04;

    public double CountCropX { get; set; } = 0.55;
    public double CountCropY { get; set; } = 0.68;
    public double CountCropWidth { get; set; } = 0.42;
    public double CountCropHeight { get; set; } = 0.28;
    public double MinimumStackCountConfidence { get; set; } = 0.2;
    public bool EnableItemRecognition { get; set; } = true;

    public double MinimumItemRecognitionSimilarity { get; set; } = 0.85;

    public double MinimumItemRecognitionMargin { get; set; } = 0.03;

    public int MaximumRecognitionCandidates { get; set; } = 3;
    public int ReferenceImageWidth { get; set; } = 872;
    public int ReferenceImageHeight { get; set; } = 391;

    public bool ScaleGridToImage { get; set; } = true;
    public bool AutoDetectGrid { get; set; } = true;

    public double MinimumGridCoverage { get; set; } = 0.80;

    public double MinimumGridDetectionScore { get; set; } = 0.15;
    public int ItemRecognitionPixelTolerance { get; set; } = 4;
    public InventoryScanProfile ScaleToImage(
    int imageWidth,
    int imageHeight)
    {
        var profile = (InventoryScanProfile)MemberwiseClone();

        if (!ScaleGridToImage)
            return profile;

        if (ReferenceImageWidth <= 0 || ReferenceImageHeight <= 0)
        {
            throw new ArgumentException(
                "Reference image dimensions must be greater than zero.");
        }

        double scaleX = imageWidth / (double)ReferenceImageWidth;
        double scaleY = imageHeight / (double)ReferenceImageHeight;

        int left = (int)Math.Round(GridX * scaleX);
        int top = (int)Math.Round(GridY * scaleY);

        int right = (int)Math.Round(
            (GridX + GridWidth) * scaleX);

        int bottom = (int)Math.Round(
            (GridY + GridHeight) * scaleY);

        profile.GridX = left;
        profile.GridY = top;

        profile.GridWidth = right - left;
        profile.GridHeight = bottom - top;

        profile.ReferenceImageWidth = imageWidth;
        profile.ReferenceImageHeight = imageHeight;

        return profile;
    }
}
