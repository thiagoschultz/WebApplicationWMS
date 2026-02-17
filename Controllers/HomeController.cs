using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;

namespace WarehouseManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalWarehouses = await _context.Warehouses.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.LowStockItems = await _context.Inventories
                .Include(i => i.Product)
                .Where(i => i.Quantity <= i.Product.MinimumStock)
                .CountAsync();

            var recentMovements = await _context.StockMovements
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .OrderByDescending(s => s.MovementDate)
                .Take(10)
                .ToListAsync();

            return View(recentMovements);
        }
    }
}