namespace BookStore.Domain.Entities;

public class StockItem
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public int Quantity { get; private set; }

    private StockItem()
    {
    }

    public static StockItem Create(Guid bookId, int quantity)
    {
        if (bookId == Guid.Empty)
        {
            throw new ArgumentException("Book Id cannot be empty.", nameof(bookId));
        }

        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
        }

        return new StockItem(Guid.NewGuid(), bookId, quantity);
    }

    private StockItem(Guid id, Guid bookId, int quantity)
    {
        Id = id;
        BookId = bookId;
        Quantity = quantity;
    }

    public void AddQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), " Quantity cannot be zero or negative.");
        }

        Quantity += quantity;
    }

    public void DecreaseQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), " Quantity cannot be zero or negative.");
        }

        if (Quantity < quantity)
        {
            throw new InvalidOperationException("Not enough books in stock.");
        }

        Quantity -= quantity;
    }
}