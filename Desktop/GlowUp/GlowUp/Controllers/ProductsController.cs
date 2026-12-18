using GlowUp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GlowUp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? category, string? search)
        {
            var query = _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term));
            }

            ViewBag.Category = category;
            ViewBag.Search = search;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.FavoriteIds = userId == null
                ? new HashSet<int>()
                : (await _context.Favorites
                        .Where(f => f.UserId == userId)
                        .Select(f => f.ProductId)
                        .ToListAsync()).ToHashSet();

            var products = await query.OrderBy(p => p.Name).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Reviews.OrderByDescending(r => r.CreatedAtUtc))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            // Recenzija prijavljenog korisnika (ako je već napisao)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.MyReview = userId == null ? null : product.Reviews.FirstOrDefault(r => r.UserId == userId);

            ViewBag.IsFavorite = userId != null &&
            await _context.Favorites.AnyAsync(f => f.UserId == userId && f.ProductId == id);

            return View(product);
        }
    }
}

