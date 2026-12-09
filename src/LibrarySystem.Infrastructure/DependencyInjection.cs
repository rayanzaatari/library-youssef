using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("LibraryDb")
            ?? throw new InvalidOperationException(
                "Missing connection string 'LibraryDb'.");

        // Register the database context and configure SQL Server.
        services.AddDbContext<LibraryDbContext>(
            options => options.UseSqlServer(connection));

        // Register Identity using my custom ApplicationUser class.
        // Identity will use LibraryDbContext to store users and roles.
        services.AddIdentity<ApplicationUser, IdentityRole>(o =>
        {
            o.Password.RequiredLength = 8;
            o.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<LibraryDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}