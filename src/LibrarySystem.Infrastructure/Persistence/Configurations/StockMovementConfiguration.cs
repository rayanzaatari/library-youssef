
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.Property(s => s.Reason)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(s => s.CreatedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasOne(s => s.Book)
            .WithMany()
            .HasForeignKey(s => s.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
