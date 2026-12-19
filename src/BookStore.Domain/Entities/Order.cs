namespace BookStore.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = new List<OrderItem>();

    public Guid Id { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal TotalPrice { get; private set; }
    public IReadOnlyList<OrderItem> OrderItems => _items.AsReadOnly();

    private Order()
    {
    }

    public static Order Create(IEnumerable<(Guid BookId, int Quantity, decimal UnitPrice)> items)
    {
        var itemList = items.ToList();

        if (!itemList.Any())
        {
            throw new InvalidOperationException("Order must contain at least one item.");
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
        };
        foreach (var item in itemList)
        {
            var orderItem = OrderItem.Create(order.Id, item.BookId, item.Quantity, item.UnitPrice);
            order._items.Add(orderItem);
        }

        order.TotalPrice = order._items.Sum(x => x.Quantity * x.UnitPrice);

        return order;
    }

    public void AddItem(Guid bookId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        var existingItem = _items.FirstOrDefault(x => x.BookId == bookId);
        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            var newItem = OrderItem.Create(Id, bookId, quantity, unitPrice);
            _items.Add(newItem);
        }

        RecalculateTotalPrice();
    }

    public void RemoveItem(Guid bookId)
    {
        var item = _items.FirstOrDefault(x => x.BookId == bookId);

        if (item is null)
        {
            throw new InvalidOperationException(
                "The specified book is not in the order.");
        }

        if (_items.Count == 1)
        {
            throw new InvalidOperationException(
                "Cannot remove the last item from an order.");
        }

        _items.Remove(item);

        RecalculateTotalPrice();
    }

    public void IncreaseItemQuantity(Guid bookId, int quantityToAdd)
    {
        if (quantityToAdd <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantityToAdd), "Quantity to add must be greater than zero.");
        }

        var item = _items.FirstOrDefault(x => x.BookId == bookId);
        if (item is null)
        {
            throw new InvalidOperationException("The specified book is not in the order.");
        }

        item.IncreaseQuantity(quantityToAdd);

        RecalculateTotalPrice();
    }

    public void DecreaseItemQuantity(Guid bookId, int quantityToSubtract)
    {
        if (quantityToSubtract <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantityToSubtract), "Quantity must be greater than zero.");
        }

        var item = _items.FirstOrDefault(x => x.BookId == bookId);
        if (item is null)
        {
            throw new InvalidOperationException("The specified book is not in the order.");
        }

        int remainingQuantity = item.Quantity - quantityToSubtract;

        if (remainingQuantity <= 0)
        {
            if (_items.Count == 1)
            {
                throw new InvalidOperationException(
                    "Cannot remove the last item. An order must contain at least one item.");
            }

            _items.Remove(item);
        }
        else
        {
            item.DecreaseQuantity(quantityToSubtract);
        }

        RecalculateTotalPrice();
    }

    private void RecalculateTotalPrice()
    {
        TotalPrice = _items.Sum(x => x.UnitPrice * x.Quantity);
    }
}