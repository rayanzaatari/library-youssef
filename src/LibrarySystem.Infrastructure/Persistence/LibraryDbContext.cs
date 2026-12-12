
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence;

// This is the main database context where I manage the data of my library system.
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options)
    // I changed DbContext to IdentityDbContext because I also need to manage
    // user accounts and authentication using ASP.NET Core Identity.
    // ApplicationUser is my custom user class that contains FullName and IsActive.
    : IdentityDbContext<ApplicationUser>(options)
{
    // These DbSets allow me to work with the main library tables in the database.
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // I call the base method first to keep the default database configurations
        // provided by ASP.NET Core Identity, including its user and role tables.
        base.OnModelCreating(builder);

        // I use this method to load all my entity configurations automatically
        // instead of configuring every entity directly inside this class.
        builder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);
    }
}
