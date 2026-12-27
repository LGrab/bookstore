namespace BookStore.Domain.Entities;

public class Cart
{
    private readonly List<CartItem> _cartItems = new List<CartItem>();
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }

    public IReadOnlyCollection<CartItem> CartItems => _cartItems.AsReadOnly();


    private Cart()
    {
    }

    public static Cart Create(Guid customerId)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("CustomerId cannot be empty", nameof(customerId));
        }

        return new Cart
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId
        };
    }

    public void AddItem(Guid bookId, int quantity)
    {
        if (bookId == Guid.Empty)
        {
            throw new ArgumentException("BookId cannot be empty", nameof(bookId));
        }

        ValidateQuantity(quantity);

        var item = FindItem(bookId);

        if (item != null)
        {
            item.IncreaseQuantity(quantity);
        }
        else
        {
            var newCartItem = CartItem.Create(Id, bookId, quantity);
            _cartItems.Add(newCartItem);
        }
    }

    public void RemoveItem(Guid bookId)
    {
        var item = FindItem(bookId);

        if (item == null)
        {
            throw new InvalidOperationException("Book is not in the shopping cart.");
        }

        _cartItems.Remove(item);
    }

    public void IncreaseQuantity(Guid bookId, int quantity)
    {
        ValidateQuantity(quantity);

        var item = FindItem(bookId);

        if (item == null)
        {
            throw new InvalidOperationException("Book is not in the shopping cart.");
        }

        item.IncreaseQuantity(quantity);
    }

    public void DecreaseQuantity(Guid bookId, int quantity)
    {
        ValidateQuantity(quantity);

        var item = FindItem(bookId);

        if (item == null)
        {
            throw new InvalidOperationException("Book is not in the shopping cart.");
        }

        if (item.Quantity <= quantity)
        {
            _cartItems.Remove(item);
            return;
        }

        item.DecreaseQuantity(quantity);
    }

    public void Clear()
    {
        _cartItems.Clear();
    }

    private CartItem? FindItem(Guid bookId)
    {
        return _cartItems.FirstOrDefault(x => x.BookId == bookId);
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }
    }
}