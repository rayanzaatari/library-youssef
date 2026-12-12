
using LibrarySystem.Application.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        // I get the Identity managers from the application services.
        // RoleManager handles roles, while UserManager handles user accounts.
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        // These are the three roles used to control access in the library system.
        string[] roles =
        [
            AppRoles.Admin,
            AppRoles.Librarian,
            AppRoles.Borrower
        ];

        // I create each role only if it does not already exist.
        // This prevents duplicate roles every time the application starts.
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(error => error.Description));

                    throw new InvalidOperationException(
                        $"Could not create the {role} role: {errors}");
                }
            }
        }

        // I read the initial Admin credentials from User Secrets.
        // This keeps the password out of the source code and repository.
        var adminEmail = configuration["Seed:AdminEmail"];
        var adminPassword = configuration["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException(
                "Admin account configuration is missing. " +
                "Configure Seed:AdminEmail and Seed:AdminPassword.");
        }

        // I check whether the first Admin account already exists.
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Administrator",
                IsActive = true,
                EmailConfirmed = true
            };

            // Identity creates the account and securely hashes its password.
            var createResult = await userManager.CreateAsync(
                adminUser,
                adminPassword);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    createResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Could not create the initial Admin account: {errors}");
            }
        }

        // I make sure the first Admin account has the Admin role.
        // This also handles the case where the account already exists.
        if (!await userManager.IsInRoleAsync(adminUser, AppRoles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(
                adminUser,
                AppRoles.Admin);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Could not assign the Admin role: {errors}");
            }
        }
    }
}
