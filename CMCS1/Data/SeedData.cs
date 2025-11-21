using Microsoft.AspNetCore.Identity;

namespace CMCS1.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = new[] { "Lecturer", "Coordinator", "Manager", "HR" };
            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                    await roleManager.CreateAsync(new IdentityRole(r));
            }

            // Create seeded users
            await EnsureUser(userManager, "lecturer@cmcs.local", "Lecturer123!", "Lecturer");
            await EnsureUser(userManager, "coordinator@cmcs.local", "Coord123!", "Coordinator");
            await EnsureUser(userManager, "manager@cmcs.local", "Manager123!", "Manager");
            await EnsureUser(userManager, "hr@cmcs.local", "Hr123!", "HR");
        }

        private static async Task EnsureUser(UserManager<IdentityUser> um, string email, string pwd, string role)
        {
            var user = await um.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await um.CreateAsync(user, pwd);
                await um.AddToRoleAsync(user, role);
            }
            else
            {
                if (!await um.IsInRoleAsync(user, role))
                    await um.AddToRoleAsync(user, role);
            }
        }
    }
}

