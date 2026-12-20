
namespace SoloSelfTracking.Models.Inventory;

public class InventorySlotResult
{
    public int Column { get; set; }
    public int Row { get; set; }

    public int X { get; set; }
    public int Y { get; set; }

    public int Width { get; set; }
    public int Height { get; set; }

    public bool IsOccupied { get; set; }

    public double OccupancyScore { get; set; }

    public int? StackCount { get; set; }
    public double? StackCountConfidence { get; set; }
    public bool IsItemOriginCandidate { get; set; }
    public InventoryItemMatch? RecognizedItem { get; set; }
    public List<InventoryItemMatch> RecognitionCandidates { get; set; } = [];
    public bool IsProcessed { get; set; }

    public bool IsPartOfRecognizedItem { get; set; }

    public int? ItemOriginRow { get; set; }

    public int? ItemOriginColumn { get; set; }

}
