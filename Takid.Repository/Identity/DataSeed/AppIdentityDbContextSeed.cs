using Microsoft.AspNetCore.Identity;
using Takid.Core.Entities.Identity;

namespace Takid.Repository.Identity.DataSeed;

public static class AppIdentityDbContextSeed
{
    public static async Task SeedUsersAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // Roles
        foreach (var role in new[] { "Admin", "Guard" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // Admin
        if (await userManager.FindByEmailAsync("admin@takid.com") == null)
        {
            var admin = new AppUser
            {
                DisplayName = "System Admin",
                UserName = "admin@takid.com",
                Email = "admin@takid.com",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin@123456");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Sample Guard Users
        var guardEmails = new[]
        {
            ("guard1@takid.com", "محمد العتيبي"),
            ("guard2@takid.com", "خالد الغامدي"),
            ("guard3@takid.com", "عبدالله القحطاني"),
            ("guard4@takid.com", "فيصل الزهراني"),
            ("guard5@takid.com", "سلطان الشهري"),
        };

        foreach (var (email, name) in guardEmails)
        {
            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new AppUser
                {
                    DisplayName = name,
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, "Guard@123456");
                await userManager.AddToRoleAsync(user, "Guard");
            }
        }
    }
}
