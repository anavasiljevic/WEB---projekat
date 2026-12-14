using GlowUp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? category)
        {
            var query = _context.Products.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            ViewBag.Category = category;
            var products = await query.OrderBy(p => p.Name).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return product == null ? NotFound() : View(product);
        }
    }
}

