using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OBAID_Pharma.Infrastructure.Data;

namespace OBAID_Pharma.Controllers
{
    // Controllers/ProductsController.cs
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(int? categoryId)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            // Populate ViewBag for category filter tabs
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.SelectedCategoryId = categoryId;

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}
