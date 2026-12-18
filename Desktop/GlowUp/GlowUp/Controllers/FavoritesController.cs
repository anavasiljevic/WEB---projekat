using System.Security.Claims;
using GlowUp.Data;
using GlowUp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoritesController(ApplicationDbContext context) => _context = context;

        // /Favorites - lista omiljenih proizvoda
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Favorites", new { area = "Admin" });
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var products = await _context.Favorites
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAtUtc)
                .Select(f => f.Product!)
                .ToListAsync();

            return View(products);
        }

        // Dodaj / ukloni iz omiljenih
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int productId, string? returnUrl)
        {
            if (User.IsInRole("Admin")) return Forbid();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Challenge();

            if (!await _context.Products.AnyAsync(p => p.Id == productId))
                return NotFound();

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

            if (favorite == null)
                _context.Favorites.Add(new Favorite { UserId = userId, ProductId = productId });
            else
                _context.Favorites.Remove(favorite);

            await _context.SaveChangesAsync();

            // Vrati korisnika na stranicu sa koje je kliknuo
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }
    }
}
