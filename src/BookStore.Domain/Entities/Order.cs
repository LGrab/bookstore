using BookStore.Domain.Enums;

namespace BookStore.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = new List<OrderItem>();
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal TotalPrice { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyList<OrderItem> OrderItems => _items.AsReadOnly();

    private Order()
    {
    }

    public static Order Create(Guid customerId, IEnumerable<(Guid BookId, int Quantity, decimal UnitPrice)> items)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));
        }

        ArgumentNullException.ThrowIfNull(items);

        var itemList = items.ToList();

        if (!itemList.Any())
        {
            throw new InvalidOperationException("Order must contain at least one item.");
        }

        if (itemList.GroupBy(x => x.BookId).Any(g => g.Count() > 1))
        {
            throw new InvalidOperationException(
                "An order cannot contain duplicate books.");
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CreatedAt = DateTime.UtcNow,
            Status = OrderStatus.Pending
        };
        foreach (var item in itemList)
        {
            var orderItem = OrderItem.Create(order.Id, item.BookId, item.Quantity, item.UnitPrice);
            order._items.Add(orderItem);
        }

        order.TotalPrice = order._items.Sum(x => x.Quantity * x.UnitPrice);

        return order;
    }

    public void ConfirmOrder()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException($"Cannot confirm an order in status {Status}.");
        }

        Status = OrderStatus.Confirmed;
    }

    public void CancelOrder()
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Order is already cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }
}