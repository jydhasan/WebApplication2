using Microsoft.AspNetCore.Identity;

namespace WebApplication2.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "SuperAdmin", "Admin", "Manager", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // আপনার existing user কে SuperAdmin বানিয়ে দিচ্ছি টেস্টের জন্য
            var existingUser = await userManager.FindByEmailAsync("s1910933181@ru.ac.bd");
            if (existingUser != null && !await userManager.IsInRoleAsync(existingUser, "SuperAdmin"))
            {
                await userManager.AddToRoleAsync(existingUser, "SuperAdmin");
            }
        }
    }
}