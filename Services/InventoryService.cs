using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ApplicationDbContext _context;

        public InventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateStockAsync(int productId, int warehouseId, int quantity, MovementType type, string reference, string notes)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Get or create inventory
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == warehouseId);

                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        ProductId = productId,
                        WarehouseId = warehouseId,
                        Quantity = 0,
                        LastUpdated = DateTime.Now
                    };
                    _context.Inventories.Add(inventory);
                }

                // Update quantity based on movement type
                switch (type)
                {
                    case MovementType.Receive:
                    case MovementType.Adjustment:
                        inventory.Quantity += quantity;
                        break;
                    case MovementType.Ship:
                    case MovementType.Transfer:
                        if (inventory.Quantity < quantity)
                            throw new InvalidOperationException("Insufficient stock");
                        inventory.Quantity -= quantity;
                        break;
                }

                inventory.LastUpdated = DateTime.Now;

                // Record movement
                var movement = new StockMovement
                {
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    Type = type,
                    Quantity = quantity,
                    MovementDate = DateTime.Now,
                    Reference = reference,
                    Notes = notes,
                    UserId = "system" // In a real app, get from current user
                };
                _context.StockMovements.Add(movement);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> GetCurrentStockAsync(int productId, int warehouseId)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == warehouseId);

            return inventory?.Quantity ?? 0;
        }

        public async Task<IEnumerable<Inventory>> GetLowStockItemsAsync()
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .Where(i => i.Quantity <= i.Product.MinimumStock)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovement>> GetStockMovementsAsync(int productId, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.StockMovements
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .Where(s => s.ProductId == productId);

            if (fromDate.HasValue)
                query = query.Where(s => s.MovementDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(s => s.MovementDate <= toDate.Value);

            return await query.OrderByDescending(s => s.MovementDate).ToListAsync();
        }
    }
}