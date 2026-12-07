using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public Title Title { get; private set; }
    public Author Author { get; private set; }
    public Isbn Isbn { get; private set; }
    public int StockQuantity { get; private set; }
    public Money Price { get; private set; }

    private Book()
    {
        Title = null!;
        Author = null!;
        Isbn = null!;
        Price = null!;
    }

    public static Book Create(Title title, Author author, Isbn isbn, int stockQuantity, Money price)
    {
        if (title == null) throw new ArgumentNullException(nameof(title), "Title required");
        if (author == null) throw new ArgumentNullException(nameof(author), "Author required");
        if (isbn == null) throw new ArgumentNullException(nameof(isbn), "Isbn required");
        if (price == null) throw new ArgumentNullException(nameof(price), "Price required");
        if (stockQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Stock quantity cannot be less than 0.");

        return new Book(Guid.NewGuid(), title, author, isbn, stockQuantity, price);
    }

    private Book(Guid id, Title title, Author author, Isbn isbn, int stockQuantity, Money price)
    {
        Id = id;
        Title = title;
        Author = author;
        Isbn = isbn;
        StockQuantity = stockQuantity;
        Price = price;
    }

    public void UpdateInformation(Title newTitle, Author newAuthor, Isbn newIsbn, Money price)
    {
        ArgumentNullException.ThrowIfNull(newTitle);
        ArgumentNullException.ThrowIfNull(newAuthor);
        ArgumentNullException.ThrowIfNull(newIsbn);
        ArgumentNullException.ThrowIfNull(price);
        
        Title = newTitle;
        Author = newAuthor;
        Isbn = newIsbn;
        Price = price;
    }

    public void ChangeTitle(Title newTitle)
    {
        Title = newTitle ?? throw new ArgumentNullException(nameof(newTitle), "Title required");
    }

    public void ChangeAuthor(Author newAuthor)
    {
        Author = newAuthor ?? throw new ArgumentNullException(nameof(newAuthor), "Author required");
    }

    public void ChangePrice(Money newPrice)
    {
        Price = newPrice ?? throw new ArgumentNullException(nameof(newPrice), "Price required");
    }
}