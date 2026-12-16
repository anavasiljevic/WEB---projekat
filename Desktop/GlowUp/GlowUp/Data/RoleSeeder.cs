using Microsoft.AspNetCore.Identity;

namespace GlowUp.Data
{
    public class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var roleName in new[] { "User", "Admin" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            // Email se čita iz User Secrets; nijedan nalog se ne pravi automatski.
            var adminEmail = services.GetRequiredService<IConfiguration>()["Admin:Email"];
            if (string.IsNullOrWhiteSpace(adminEmail)) return;

            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser != null && !await userManager.IsInRoleAsync(adminUser, "Admin"))
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

