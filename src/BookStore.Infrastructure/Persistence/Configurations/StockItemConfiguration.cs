using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Persistence.Configurations;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BookId)
            .IsRequired();

        builder.HasOne<Book>()
            .WithOne()
            .HasForeignKey<StockItem>(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.Quantity)
            .IsRequired();
    }
}