namespace BookStore.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid BookId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private OrderItem()
    {
    }

    internal static OrderItem Create(Guid orderId, Guid bookId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");
        }

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            BookId = bookId,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
    }

    public void IncreaseQuantity(int additionalQuantity)
    {
        if (additionalQuantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(additionalQuantity), "Quantity must be greater than zero.");
        }

        Quantity += additionalQuantity;
    }

    public void DecreaseQuantity(int quantityToSubtract)
    {
        if (quantityToSubtract <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantityToSubtract), "Quantity must be greater than zero.");
        }
        
        if (quantityToSubtract >= Quantity)
        {
            throw new InvalidOperationException(
                "Quantity cannot be reduced to zero or below.");
        }

        Quantity -= quantityToSubtract;
    }
}