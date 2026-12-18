using GlowUp.Data;
using GlowUp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class FavoritesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoritesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            // 1) Rang lista: koliko puta je svaki proizvod dodat u omiljene
            var top = await _context.Favorites
                .AsNoTracking()
                .GroupBy(f => new { f.ProductId, f.Product!.Name, f.Product.Category })
                .Select(g => new FavoriteProductRow
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    Category = g.Key.Category,
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .ThenBy(r => r.ProductName)
                .ToListAsync();

            // 2) Sva dodavanja, od najnovijeg
            var favorites = await _context.Favorites
                .AsNoTracking()
                .Include(f => f.Product)
                .OrderByDescending(f => f.CreatedAtUtc)
                .ToListAsync();

            // Email korisnika (Favorites čuva samo UserId)
            var userIds = favorites.Select(f => f.UserId).Distinct().ToList();
            var emails = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Email ?? u.UserName ?? u.Id);

            var model = new FavoriteStatsViewModel
            {
                TopProducts = top,
                Entries = favorites.Select(f => new FavoriteEntryRow
                {
                    ProductName = f.Product?.Name ?? "",
                    UserEmail = emails.TryGetValue(f.UserId, out var e) ? e : f.UserId,
                    CreatedAtUtc = f.CreatedAtUtc
                }).ToList()
            };

            return View(model);
        }
    }
}
