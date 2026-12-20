
using BookStore.Domain.Entities;

namespace BookStore.Domain.UnitTests.Entities;

public class OrderItemTests
{
    private readonly Guid _orderId = Guid.NewGuid();
    private readonly Guid _bookId = Guid.NewGuid();

    [Fact]
    public void Create_ShouldCreateOrderItem_WhenValidDataAreProvided()
    {
        // Arrange
        var quantity = 2;
        var unitPrice = 150m;

        // Act
        var item = OrderItem.Create(
            _orderId,
            _bookId,
            quantity,
            unitPrice);

        // Assert
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(_orderId, item.OrderId);
        Assert.Equal(_bookId, item.BookId);
        Assert.Equal(quantity, item.Quantity);
        Assert.Equal(unitPrice, item.UnitPrice);
    }

    [Fact]
    public void Create_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZero()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => OrderItem.Create(_orderId, _bookId, 0, 100m));
    }

    [Fact]
    public void Create_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsNegative()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => OrderItem.Create(_orderId, _bookId, -1, 100m));
    }

    [Fact]
    public void Create_ShouldThrowArgumentOutOfRangeException_WhenUnitPriceIsNegative()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => OrderItem.Create(_orderId, _bookId, 1, -100m));
    }

    [Fact]
    public void Create_ShouldAllowZeroUnitPrice()
    {
        // Act
        var item = OrderItem.Create(_orderId, _bookId, 1, 0m);

        // Assert
        Assert.Equal(0m, item.UnitPrice);
    }

    [Fact]
    public void IncreaseQuantity_ShouldIncreaseQuantity_WhenValidQuantityIsProvided()
    {
        // Arrange
        var item = CreateOrderItem(quantity: 2);

        // Act
        item.IncreaseQuantity(3);

        // Assert
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void IncreaseQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZero()
    {
        // Arrange
        var item = CreateOrderItem();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => item.IncreaseQuantity(0));
    }

    [Fact]
    public void IncreaseQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsNegative()
    {
        // Arrange
        var item = CreateOrderItem();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => item.IncreaseQuantity(-1));
    }

    [Fact]
    public void DecreaseQuantity_ShouldDecreaseQuantity_WhenValidQuantityIsProvided()
    {
        // Arrange
        var item = CreateOrderItem(quantity: 5);

        // Act
        item.DecreaseQuantity(2);

        // Assert
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void DecreaseQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZero()
    {
        // Arrange
        var item = CreateOrderItem();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => item.DecreaseQuantity(0));
    }

    [Fact]
    public void DecreaseQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsNegative()
    {
        // Arrange
        var item = CreateOrderItem();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => item.DecreaseQuantity(-1));
    }

    [Fact]
    public void DecreaseQuantity_ShouldThrowInvalidOperationException_WhenQuantityReachesZero()
    {
        // Arrange
        var item = CreateOrderItem(quantity: 3);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => item.DecreaseQuantity(3));

        // Assert state was not changed
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void DecreaseQuantity_ShouldThrowInvalidOperationException_WhenQuantityBecomesNegative()
    {
        // Arrange
        var item = CreateOrderItem(quantity: 3);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => item.DecreaseQuantity(5));

        // Assert state was not changed
        Assert.Equal(3, item.Quantity);
    }
    private OrderItem CreateOrderItem(int quantity = 1)
    {
        return OrderItem.Create(
            _orderId,
            _bookId,
            quantity,
            100m);
    }
}
