using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasConversion(
                title => title.Value,
                value => new Title(value))
            .HasColumnName("Title")
            .IsRequired()
            .HasMaxLength(200);

        builder.OwnsOne(x => x.Author, authorBuilder =>
        {
            authorBuilder.Property(a => a.FirstName)
                .HasColumnName("AuthorFirstName")
                .IsRequired()
                .HasMaxLength(100);

            authorBuilder.Property(a => a.LastName)
                .HasColumnName("AuthorLastName")
                .IsRequired()
                .HasMaxLength(100);
        });

        builder.Property(x => x.Isbn)
            .HasConversion(
                isbn => isbn.Value,
                value => new Isbn(value))
            .HasColumnName("Isbn")
            .IsRequired()
            .HasMaxLength(13);

        builder.HasIndex(x => x.Isbn)
            .IsUnique();

        builder.OwnsOne(x => x.Price, priceBuilder =>
        {
            priceBuilder.Property(p => p.Amount)
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2)
                .IsRequired();

            priceBuilder.Property(p => p.Currency)
                .HasColumnName("PriceCurrency")
                .IsRequired()
                .HasMaxLength(3);
        });
    }
}