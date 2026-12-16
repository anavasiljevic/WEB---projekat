using GlowUp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        public static readonly string[] FulfillmentStatuses =
            { "New", "Preparing", "Ready", "Shipped", "Delivered" };

        private readonly ApplicationDbContext _context;
        public OrdersController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders.AsNoTracking()
                .OrderByDescending(o => o.CreatedAtUtc).ToListAsync();

            // Email kupca umesto dugackog ID-ja
            var userIds = orders.Select(o => o.UserId).Distinct().ToList();
            ViewBag.Emails = await _context.Users.Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Email ?? "");
            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders.AsNoTracking().Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();

            ViewBag.Email = await _context.Users.Where(u => u.Id == order.UserId)
                .Select(u => u.Email).FirstOrDefaultAsync();
            return View(order);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFulfillment(int id, string fulfillmentStatus)
        {
            if (!FulfillmentStatuses.Contains(fulfillmentStatus)) return BadRequest();
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            // Status uplate menja samo Stripe webhook. Salju se samo placene porudzbine.
            if (order.Status != "Paid")
            {
                TempData["Error"] = "Može se obrađivati samo plaćena porudžbina.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.FulfillmentStatus = fulfillmentStatus;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Status isporuke je izmenjen.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
