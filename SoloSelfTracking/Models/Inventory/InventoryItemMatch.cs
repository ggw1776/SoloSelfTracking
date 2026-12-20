namespace SoloSelfTracking.Models.Inventory;

public class InventoryItemMatch
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;

    public int WidthInCells { get; set; }
    public int HeightInCells { get; set; }

    public double Similarity { get; set; }
}