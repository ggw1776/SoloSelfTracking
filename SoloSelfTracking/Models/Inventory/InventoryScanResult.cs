
namespace SoloSelfTracking.Models.Inventory;

public class InventoryScanResult
{
    public int ImageWidth { get; set; }
    public int ImageHeight { get; set; }

    public int Rows { get; set; }
    public int Columns { get; set; }
    public int GridX { get; set; }
    public int GridY { get; set; }

    public int GridWidth { get; set; }
    public int GridHeight { get; set; }

    public double CellWidth =>
        GridWidth / (double)Columns;

    public double CellHeight =>
        GridHeight / (double)Rows;

    public List<InventorySlotResult> Slots { get; set; } = [];

    public int OccupiedSlotCount =>
        Slots.Count(x => x.IsOccupied);

    public IEnumerable<InventorySlotResult> ItemOrigins =>
    Slots.Where(x => x.IsItemOriginCandidate);

    public IEnumerable<InventorySlotResult> RecognizedItems =>
        Slots.Where(x => x.RecognizedItem != null);

    public IEnumerable<InventorySlotResult> UnrecognizedItems =>
        Slots.Where(x =>
            x.IsItemOriginCandidate &&
            x.RecognizedItem == null);

    public int ItemOriginCount =>
        ItemOrigins.Count();

    public int RecognizedItemCount =>
        RecognizedItems.Count();

    public int UnrecognizedItemCount =>
        UnrecognizedItems.Count();
}
