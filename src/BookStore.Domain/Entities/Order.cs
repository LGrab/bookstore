using System.Data.Common;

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
}