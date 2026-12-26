namespace BookStore.Domain.Entities;

public class CartItem
{
    public Guid Id { get; private set; }
    public Guid CartId { get; private set; }
    public Guid BookId { get; private set; }
    public int Quantity { get; private set; }

    private CartItem()
    {
    }

    internal static CartItem Create(Guid cartId, Guid bookId, int quantity)
    {
        if (cartId == Guid.Empty)
        {
            throw new ArgumentException("Cart ID cannot be empty.", nameof(cartId));
        }

        if (bookId == Guid.Empty)
        {
            throw new ArgumentException("Book ID cannot be empty.", nameof(bookId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        return new CartItem
        {
            Id = Guid.NewGuid(),
            CartId = cartId,
            BookId = bookId,
            Quantity = quantity
        };
    }

    public void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        Quantity = checked(Quantity + quantity);
    }

    public void DecreaseQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        if (quantity >= Quantity)
        {
            throw new InvalidOperationException(
                $"Cannot decrease quantity by {quantity} because current quantity is {Quantity}.");
        }

        Quantity -= quantity;
    }
}