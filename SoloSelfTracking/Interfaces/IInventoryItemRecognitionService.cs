using OpenCvSharp;
using SoloSelfTracking.Models.Inventory;

namespace SoloSelfTracking.Interfaces;

public interface IInventoryItemRecognitionService
{
    int ReferenceCount { get; }

    List<InventoryItemMatch> Recognize(
        Mat slot,
        InventoryScanProfile profile);
}