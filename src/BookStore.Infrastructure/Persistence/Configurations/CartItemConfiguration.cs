using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Persistence.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.CartId)
            .IsRequired();
        
        builder.Property(x => x.BookId)
            .IsRequired();
        
        builder.Property(x => x.Quantity)
            .IsRequired();
        
        builder.HasIndex(x => new { x.CartId, x.BookId })
            .IsUnique();
    }
}