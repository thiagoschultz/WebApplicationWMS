using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
            return View(products);
        }

        //public async Task<IActionResult> Create()
        //{
        //    var viewModel = new ProductViewModel
        //    {
        //        Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name")
        //    };
        //    return View(viewModel);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(ProductViewModel viewModel)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var product = new Product
        //        {
        //            Name = viewModel.Name,
        //            Description = viewModel.Description,
        //            SKU = viewModel.SKU,
        //            Price = viewModel.Price,
        //            CategoryId = viewModel.CategoryId,
        //            MinimumStock = viewModel.MinimumStock,
        //            MaximumStock = viewModel.MaximumStock
        //        };

        //        _context.Add(product);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }

        //    viewModel.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", viewModel.CategoryId);
        //    return View(viewModel);
        //}

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            //var viewModel = new ProductViewModel
            //{
            //    Id = product.Id,
            //    Name = product.Name,
            //    Description = product.Description,
            //    SKU = product.SKU,
            //    Price = product.Price,
            //    CategoryId = product.CategoryId,
            //    MinimumStock = product.MinimumStock,
            //    MaximumStock = product.MaximumStock,
            //    Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId)
            //};

            //return View(viewModel);

            return View(false);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, ProductViewModel viewModel)
        //{
        //    if (id != viewModel.Id)
        //        return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            var product = await _context.Products.FindAsync(id);
        //            if (product == null)
        //                return NotFound();

        //            product.Name = viewModel.Name;
        //            product.Description = viewModel.Description;
        //            product.SKU = viewModel.SKU;
        //            product.Price = viewModel.Price;
        //            product.CategoryId = viewModel.CategoryId;
        //            product.MinimumStock = viewModel.MinimumStock;
        //            product.MaximumStock = viewModel.MaximumStock;

        //            _context.Update(product);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!ProductExists(viewModel.Id))
        //                return NotFound();
        //            else
        //                throw;
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }

        //    viewModel.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", viewModel.CategoryId);
        //    return View(viewModel);
        //}

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Inventories)
                    .ThenInclude(i => i.Warehouse)
                .Include(p => p.StockMovements)
                    .ThenInclude(s => s.Warehouse)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}