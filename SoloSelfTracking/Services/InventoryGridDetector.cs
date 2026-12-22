using OpenCvSharp;
using SoloSelfTracking.Models.Inventory;

namespace SoloSelfTracking.Services;

public static class InventoryGridDetector
{
    public static OpenCvSharp.Rect Detect(
        Mat image,
        InventoryScanProfile profile)
    {
        using var gray = new Mat();
        using var horizontalGradient = new Mat();
        using var verticalGradient = new Mat();

        Cv2.CvtColor(
            image,
            gray,
            ColorConversionCodes.BGR2GRAY);

        // Vertical grid lines.
        Cv2.Sobel(
            gray,
            verticalGradient,
            MatType.CV_32F,
            1,
            0,
            3);

        // Horizontal grid lines.
        Cv2.Sobel(
            gray,
            horizontalGradient,
            MatType.CV_32F,
            0,
            1,
            3);

        double[] xProjection = BuildProjection(
            verticalGradient,
            true);

        double[] yProjection = BuildProjection(
            horizontalGradient,
            false);

        NormalizeProjection(xProjection);
        NormalizeProjection(yProjection);

        double maximumCellSize = Math.Min(
            image.Width / (double)profile.Columns,
            image.Height / (double)profile.Rows);

        double minimumCellSize = Math.Max(
            2,
            maximumCellSize * profile.MinimumGridCoverage);

        double bestScore = double.NegativeInfinity;

        OpenCvSharp.Rect? bestGrid = null;

        // Search possible square cell sizes.
        for (double cellSize = minimumCellSize;
             cellSize <= maximumCellSize;
             cellSize += 0.1)
        {
            int gridWidth = (int)Math.Round(
                cellSize * profile.Columns);

            int gridHeight = (int)Math.Round(
                cellSize * profile.Rows);

            if (gridWidth > image.Width ||
                gridHeight > image.Height)
            {
                continue;
            }

            var (x, xScore) = FindBestOffset(
                xProjection,
                cellSize,
                profile.Columns);

            var (y, yScore) = FindBestOffset(
                yProjection,
                cellSize,
                profile.Rows);

            if (x < 0 || y < 0)
                continue;

            double score = (xScore + yScore) / 2.0;

            if (score <= bestScore)
                continue;

            bestScore = score;

            bestGrid = new OpenCvSharp.Rect(
                x,
                y,
                gridWidth,
                gridHeight);
        }

        if (bestGrid == null ||
            bestScore < profile.MinimumGridDetectionScore)
        {
            throw new InvalidOperationException(
                $"Unable to detect inventory grid. " +
                $"Detection score: {bestScore:F3}");
        }

        return bestGrid.Value;
    }

    private static double[] BuildProjection(
        Mat gradient,
        bool vertical)
    {
        int length = vertical
            ? gradient.Width
            : gradient.Height;

        int sampleCount = vertical
            ? gradient.Height
            : gradient.Width;

        var projection = new double[length];

        for (int position = 0;
             position < length;
             position++)
        {
            double sum = 0;

            for (int sample = 0;
                 sample < sampleCount;
                 sample++)
            {
                float value = vertical
                    ? gradient.At<float>(sample, position)
                    : gradient.At<float>(position, sample);

                sum += Math.Abs(value);
            }

            projection[position] = sum / sampleCount;
        }

        return projection;
    }

    private static void NormalizeProjection(
        double[] projection)
    {
        double maximum = projection.Max();

        if (maximum <= 0)
            return;

        for (int i = 0; i < projection.Length; i++)
        {
            projection[i] /= maximum;
        }
    }

    private static (int Offset, double Score) FindBestOffset(
        double[] projection,
        double cellSize,
        int cellCount)
    {
        int gridSize = (int)Math.Round(
            cellSize * cellCount);

        int maximumOffset = projection.Length - gridSize;

        int bestOffset = -1;

        double bestScore = double.NegativeInfinity;

        for (int offset = 0;
             offset <= maximumOffset;
             offset++)
        {
            double score = 0;

            // Score internal grid lines rather than
            // relying on the decorative outer border.
            for (int line = 1; line < cellCount; line++)
            {
                int position = (int)Math.Round(
                    offset + line * cellSize);

                score += GetWeightedPeak(
    projection,
    position);
            }

            score /= cellCount - 1;

            if (score > bestScore)
            {
                bestScore = score;
                bestOffset = offset;
            }
        }

        return (bestOffset, bestScore);
    }

    private static double GetLocalPeak(
        double[] projection,
        int position,
        int radius)
    {
        double maximum = 0;

        int start = Math.Max(0, position - radius);

        int end = Math.Min(
            projection.Length - 1,
            position + radius);

        for (int i = start; i <= end; i++)
        {
            maximum = Math.Max(
                maximum,
                projection[i]);
        }

        return maximum;
    }
    private static double GetWeightedPeak(
    double[] projection,
    int position)
    {
        if (position < 0 ||
            position >= projection.Length)
        {
            return 0;
        }

        double score = projection[position] * 0.6;

        if (position > 0)
            score += projection[position - 1] * 0.2;

        if (position < projection.Length - 1)
            score += projection[position + 1] * 0.2;

        return score;
    }
}