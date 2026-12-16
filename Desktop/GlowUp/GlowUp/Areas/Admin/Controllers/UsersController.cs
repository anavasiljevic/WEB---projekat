using GlowUp.Data;
using GlowUp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlowUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            var rows = new List<AdminUserRowViewModel>();
            foreach (var user in users)
            {
                rows.Add(new AdminUserRowViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "(bez email adrese)",
                    EmailConfirmed = user.EmailConfirmed,
                    IsAdmin = await _userManager.IsInRoleAsync(user, "Admin")
                });
            }
            return View(rows);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SetAdmin(string id, bool makeAdmin)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            if (!await _roleManager.RoleExistsAsync("Admin")) return StatusCode(500);

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (makeAdmin && !isAdmin)
                await _userManager.AddToRoleAsync(user, "Admin");

            if (!makeAdmin && isAdmin)
            {
                if (user.Id == _userManager.GetUserId(User))
                {
                    TempData["Error"] = "Ne možete ukloniti sopstvenu Admin ulogu.";
                    return RedirectToAction(nameof(Index));
                }

                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    TempData["Error"] = "Sistem mora da zadrži bar jednog administratora.";
                    return RedirectToAction(nameof(Index));
                }
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            }

            TempData["Success"] = "Uloga korisnika je izmenjena.";
            return RedirectToAction(nameof(Index));
        }
    }
}