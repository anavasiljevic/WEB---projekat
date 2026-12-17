using GlowUp.Data;
using GlowUp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        // Kategorije koje postoje u GlowUp prodavnici
        public static readonly string[] Categories = { "Lice", "Kosa" };

        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context) => _context = context;

        // READ - lista svih proizvoda (sa filterom po kategoriji)
        public async Task<IActionResult> Index(string? category)
        {
            var query = _context.Products.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            ViewBag.Category = category;
            var products = await query.OrderBy(p => p.Category).ThenBy(p => p.Name).ToListAsync();
            return View(products);
        }

        // READ - detalji jednog proizvoda
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return product == null ? NotFound() : View(product);
        }

        // CREATE
        public IActionResult Create() => View(new Product { Category = "Lice" });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!Categories.Contains(product.Category))
                ModelState.AddModelError(nameof(Product.Category), "Izaberite kategoriju Lice ili Kosa.");
            if (!ModelState.IsValid) return View(product);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Proizvod je dodat.";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            return product == null ? NotFound() : View(product);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product input)
        {
            if (!Categories.Contains(input.Category))
                ModelState.AddModelError(nameof(Product.Category), "Izaberite kategoriju Lice ili Kosa.");
            if (!ModelState.IsValid)
            {
                input.Id = id;
                return View(input);
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            // Menjamo samo dozvoljena polja; Id iz forme se ne uzima kao autoritet.
            product.Name = input.Name;
            product.Category = input.Category;
            product.Description = input.Description;
            product.Price = input.Price;
            product.StockQuantity = input.StockQuantity;
            product.ImageUrl = input.ImageUrl;
            product.HowToUse = input.HowToUse;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Proizvod je izmenjen.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return product == null ? NotFound() : View(product);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Proizvod je obrisan.";
            return RedirectToAction(nameof(Index));
        }
    }
}
