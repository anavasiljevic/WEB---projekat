using GlowUp.Data;
using GlowUp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                ProductCount = await _context.Products.CountAsync(),
                FaceProductCount = await _context.Products.CountAsync(p => p.Category == "Lice"),
                HairProductCount = await _context.Products.CountAsync(p => p.Category == "Kosa"),
                LowStockCount = await _context.Products.CountAsync(p => p.StockQuantity <= 5),
                OrderCount = await _context.Orders.CountAsync(),
                PaidOrderCount = await _context.Orders.CountAsync(o => o.Status == "Paid"),
                PendingPaymentCount = await _context.Orders.CountAsync(o => o.Status == "Pending")
            };
            return View(model);
        }
    }
}
