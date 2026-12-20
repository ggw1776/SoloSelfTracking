
using SoloSelfTracking.Models.Inventory;

namespace SoloSelfTracking.Interfaces;

public interface IInventoryScanningService
{
    Task<InventoryScanResult> ScanAsync(Stream image, InventoryScanProfile profile, CancellationToken cancellationToken = default);
}
