
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Infrastructure.Persistence.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        // Every loan must have a borrower, so BorrowerId cannot be empty.
        builder.Property(l => l.BorrowerId).IsRequired();

        // Each loan belongs to one user, but a user can have multiple loans.
        // BorrowerId connects the Loan table to the Identity users table.
        // I use Restrict to prevent deleting a user who still has loan records.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(l => l.BorrowerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Each loan is linked to one book, and the same book can appear
        // in multiple loan records over time.
        // I prevent deleting a book that still has related loans.
        builder.HasOne(l => l.Book)
            .WithMany()
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
