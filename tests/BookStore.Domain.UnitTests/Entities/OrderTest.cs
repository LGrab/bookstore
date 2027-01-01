using BookStore.Domain.Entities;
using BookStore.Domain.Enums;

namespace BookStore.Domain.UnitTests.Entities;

public class OrderTests
{
    private readonly Guid _bookId = Guid.NewGuid();
    private readonly Guid _customerId = Guid.NewGuid();

    [Fact]
    public void Create_ShouldCreateOrder_WhenValidItemsAreProvided()
    {
        // Arrange
        var items = new[]
        {
            (BookId: _bookId, Quantity: 2, UnitPrice: 100m),
            (BookId: Guid.NewGuid(), Quantity: 1, UnitPrice: 200m)
        };

        // Act
        var order = Order.Create(_customerId, items);

        // Assert
        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(_customerId, order.CustomerId);
        Assert.NotEqual(default, order.CreatedAt);
        Assert.Equal(400m, order.TotalPrice);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(2, order.OrderItems.Count);
    }

    [Fact]
    public void Create_ShouldThrowArgumentNullException_WhenItemsAreNull()
    {
        // Arrange
        IEnumerable<(Guid BookId, int Quantity, decimal UnitPrice)> items = null!;

        // Act and Assert
        Assert.Throws<ArgumentNullException>(
            () => Order.Create(_customerId, items));
    }

    [Fact]
    public void Create_ShouldThrowInvalidOperationException_WhenItemsAreEmpty()
    {
        // Arrange
        var items = Array.Empty<(Guid BookId, int Quantity, decimal UnitPrice)>();

        // Act and Assert
        Assert.Throws<InvalidOperationException>(
            () => Order.Create(_customerId, items));
    }

    [Fact]
    public void Create_ShouldThrowInvalidOperationException_WhenDuplicateBooksExist()
    {
        // Arrange
        var items = new[]
        {
            (_bookId, 1, 100m),
            (_bookId, 2, 100m)
        };

        // Act and Assert
        Assert.Throws<InvalidOperationException>(
            () => Order.Create(_customerId, items));
    }

    [Fact]
    public void Confirm_ShouldChangeStatusToConfirmed_WhenOrderIsPending()
    {
        // Arrange
        var order = CreateOrder();

        // Act
        order.ConfirmOrder();

        // Assert
        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Confirm_ShouldThrowInvalidOperationException_WhenOrderIsAlreadyConfirmed()
    {
        // Arrange
        var order = CreateOrder();
        order.ConfirmOrder();

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => order.ConfirmOrder());
    }

    [Fact]
    public void Confirm_ShouldThrowInvalidOperationException_WhenOrderIsCancelled()
    {
        // Arrange
        var order = CreateOrder();
        order.CancelOrder();

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => order.ConfirmOrder());
    }

    [Fact]
    public void CancelOrder_ShouldChangeStatusToCancelled_WhenOrderIsPending()
    {
        // Arrange
        var order = CreateOrder();

        // Act
        order.CancelOrder();

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void CancelOrder_ShouldChangeStatusToCancelled_WhenOrderIsConfirmed()
    {
        // Arrange
        var order = CreateOrder();
        order.ConfirmOrder();

        // Act
        order.CancelOrder();

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void CancelOrder_ShouldThrowInvalidOperationException_WhenOrderIsAlreadyCancelled()
    {
        // Arrange
        var order = CreateOrder();
        order.CancelOrder();

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => order.CancelOrder());
    }

    private Order CreateOrder()
    {
        return Order.Create(_customerId, new[]
        {
            (_bookId, 1, 100m)
        });
    }
}