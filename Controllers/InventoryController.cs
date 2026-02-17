using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.ViewModels;
using IInventoryService = WarehouseManagementSystem.Services.IInventoryService;

namespace WarehouseManagementSystem.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IInventoryService _inventoryService;

        public InventoryController(ApplicationDbContext context, IInventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        public async Task<IActionResult> Index(int? warehouseId)
        {
            var query = _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .AsQueryable();

            if (warehouseId.HasValue)
                query = query.Where(i => i.WarehouseId == warehouseId);

            var inventories = await query.ToListAsync();

            ViewBag.Warehouses = new SelectList(await _context.Warehouses.ToListAsync(), "Id", "Name", warehouseId);
            return View(inventories);
        }

        public async Task<IActionResult> Movement()
        {
            var viewModel = new StockMovementViewModel
            {
                //Products = new SelectList(await _context.Products.ToListAsync(), "Id", "Name"),
                //Warehouses = new SelectList(await _context.Warehouses.ToListAsync(), "Id", "Name")
            };
            //return View(viewModel);
            return View(false);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Movement(StockMovementViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _inventoryService.UpdateStockAsync(
                        viewModel.ProductId,
                        viewModel.WarehouseId,
                        viewModel.Quantity,
                        viewModel.Type,
                        viewModel.Reference,
                        viewModel.Notes);

                    TempData["Success"] = "Stock movement recorded successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "An error occurred while processing the movement.");
                }
            }

            //viewModel.Products = new SelectList(await _context.Products.ToListAsync(), "Id", "Name", viewModel.ProductId);
            //viewModel.Warehouses = new SelectList(await _context.Warehouses.ToListAsync(), "Id", "Name", viewModel.WarehouseId);
            //return View(false);

            return View(false);
        }

        public async Task<IActionResult> LowStock()
        {
            var lowStockItems = await _inventoryService.GetLowStockItemsAsync();
            return View(lowStockItems);
        }

        public async Task<IActionResult> History(int productId, DateTime? fromDate, DateTime? toDate)
        {
            var movements = await _inventoryService.GetStockMovementsAsync(productId, fromDate, toDate);
            ViewBag.Product = await _context.Products.FindAsync(productId);
            return View(movements);
        }
    }
}