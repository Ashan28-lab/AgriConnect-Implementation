using AgriConnect.AdminService.Entities;
using Microsoft.AspNetCore.Identity;

namespace AgriConnect.AdminService.Data;

public static class AdminIdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<AdminIdentityUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        // Read initial Admin credentials from User Secrets
        var email = configuration["InitialAdmin:Email"];
        var password = configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Initial Admin credentials are missing from User Secrets.");
        }

        // Create Admin role if it does not exist
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole<Guid>("Admin"));

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not create Admin role: " +
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        // Check whether the initial Admin already exists
        var adminUser = await userManager.FindByEmailAsync(email);

        if (adminUser == null)
        {
            adminUser = new AdminIdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var userResult = await userManager.CreateAsync(
                adminUser,
                password);

            if (!userResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not create initial Admin account: " +
                    string.Join("; ", userResult.Errors.Select(e => e.Description)));
            }
        }

        // Ensure the account has the Admin role
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            var addRoleResult = await userManager.AddToRoleAsync(
                adminUser,
                "Admin");

            if (!addRoleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not assign Admin role: " +
                    string.Join("; ", addRoleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}