using Microsoft.AspNetCore.Identity;

namespace Authentication.Data
{
    // Seeds default roles into the database on app startup
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            // Get the role manager service from DI
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Define roles to create
            string[] roles = { "Admin", "User", "Teacher" , "Lab Assistant", "Helper", "Student" };

            foreach (var role in roles)
            {
                // Skip if role already exists
                if (!await roleManager.RoleExistsAsync(role))
                {
                    // Save role to AspNetRoles table
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
