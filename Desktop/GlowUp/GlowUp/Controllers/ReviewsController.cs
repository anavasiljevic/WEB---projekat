using System.Security.Claims;
using GlowUp.Data;
using GlowUp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Controllers
{
    [Authorize] // samo prijavljeni korisnici
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context) => _context = context;

        // Dodavanje nove ili izmena postojeće recenzije
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(int productId, int rating, string? comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Challenge();

            if (!await _context.Products.AnyAsync(p => p.Id == productId))
                return NotFound();

            comment = comment?.Trim() ?? "";
            if (rating < 1 || rating > 5 || comment.Length == 0 || comment.Length > 1000)
            {
                TempData["ReviewError"] = "Izaberi ocenu od 1 do 5 i napiši komentar (najviše 1000 znakova).";
                return BackToProduct(productId);
            }

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);

            if (review == null)
            {
                review = new Review
                {
                    ProductId = productId,
                    UserId = userId,
                    UserName = User.Identity?.Name ?? "Korisnik"
                };
                _context.Reviews.Add(review);
            }

            review.Rating = rating;
            review.Comment = comment;
            review.CreatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["ReviewSuccess"] = "Hvala! Tvoja recenzija je sačuvana.";
            return BackToProduct(productId);
        }

        // Brisanje: korisnik briše svoju, admin bilo koju
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (review.UserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            TempData["ReviewSuccess"] = "Recenzija je obrisana.";
            return BackToProduct(review.ProductId);
        }

        private IActionResult BackToProduct(int productId) =>
            RedirectToAction("Details", "Products", new { id = productId }, "recenzije");
    }
}
