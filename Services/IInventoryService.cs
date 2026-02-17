using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services
{
    public interface IInventoryService
    {
        Task<bool> UpdateStockAsync(int productId, int warehouseId, int quantity, MovementType type, string reference, string notes);
        Task<int> GetCurrentStockAsync(int productId, int warehouseId);
        Task<IEnumerable<Inventory>> GetLowStockItemsAsync();
        Task<IEnumerable<StockMovement>> GetStockMovementsAsync(int productId, DateTime? fromDate, DateTime? toDate);
    }
}