
using BookStore.Domain.Entities;

namespace BookStore.Domain.UnitTests.Entities;

public class OrderTests
{
    private readonly Guid _bookId = Guid.NewGuid();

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
        var order = Order.Create(items);

        // Assert
        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.NotEqual(default, order.CreatedAt);
        Assert.Equal(400m, order.TotalPrice);
        Assert.Equal(2, order.OrderItems.Count);
    }

    [Fact]
    public void Create_ShouldThrowArgumentNullException_WhenItemsAreNull()
    {
        // Arrange
        IEnumerable<(Guid BookId, int Quantity, decimal UnitPrice)> items = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => Order.Create(items));
    }

    [Fact]
    public void Create_ShouldThrowInvalidOperationException_WhenItemsAreEmpty()
    {
        // Arrange
        var items = Array.Empty<(Guid BookId, int Quantity, decimal UnitPrice)>();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => Order.Create(items));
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

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => Order.Create(items));
    }

    [Fact]
    public void AddItem_ShouldAddNewItem_WhenBookDoesNotExist()
    {
        // Arrange
        var order = CreateOrder();
        var newBookId = Guid.NewGuid();

        // Act
        order.AddItem(newBookId, 2, 100m);

        // Assert
        Assert.Equal(2, order.OrderItems.Count);
        Assert.Equal(300m, order.TotalPrice);
    }

    [Fact]
    public void AddItem_ShouldIncreaseQuantity_WhenBookAlreadyExists()
    {
        // Arrange
        var order = CreateOrder();

        // Act
        order.AddItem(_bookId, 2, 100m);
        order.AddItem(_bookId, 3, 100m);

        // Assert
        Assert.Single(order.OrderItems);
        Assert.Equal(6, order.OrderItems.First().Quantity);
        Assert.Equal(600m, order.TotalPrice);
    }

    [Fact]
    public void AddItem_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZero()
    {
        // Arrange
        var order = CreateOrder();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => order.AddItem(_bookId, 0, 100m));
    }

    [Fact]
    public void RemoveItem_ShouldRemoveItem_WhenMultipleItemsExist()
    {
        // Arrange
        var order = Order.Create(new[]
        {
            (_bookId, 1, 100m),
            (Guid.NewGuid(), 1, 200m)
        });

        // Act
        order.RemoveItem(_bookId);

        // Assert
        Assert.Single(order.OrderItems);
        Assert.Equal(200m, order.TotalPrice);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenRemovingLastItem()
    {
        // Arrange
        var order = CreateOrder();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.RemoveItem(_bookId));

        // Assert state was not changed
        Assert.Single(order.OrderItems);
        Assert.Equal(100m, order.TotalPrice);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenBookDoesNotExist()
    {
        // Arrange
        var order = CreateOrder();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.RemoveItem(Guid.NewGuid()));

        Assert.Single(order.OrderItems);
    }

    [Fact]
    public void IncreaseItemQuantity_ShouldIncreaseQuantity_WhenBookExists()
    {
        // Arrange
        var order = CreateOrder();

        // Act
        order.IncreaseItemQuantity(_bookId, 3);

        // Assert
        Assert.Equal(4, order.OrderItems.First().Quantity);
        Assert.Equal(400m, order.TotalPrice);
    }

    [Fact]
    public void DecreaseItemQuantity_ShouldDecreaseQuantity_WhenQuantityRemainsPositive()
    {
        // Arrange
        var order = Order.Create(new[]
        {
            (_bookId, 5, 100m),
            (Guid.NewGuid(), 1, 200m)
        });

        // Act
        order.DecreaseItemQuantity(_bookId, 2);

        // Assert
        var item = order.OrderItems.First(x => x.BookId == _bookId);

        Assert.Equal(3, item.Quantity);
        Assert.Equal(500m, order.TotalPrice);
    }

    [Fact]
    public void DecreaseItemQuantity_ShouldRemoveItem_WhenQuantityReachesZero()
    {
        // Arrange
        var order = Order.Create(new[]
        {
            (_bookId, 2, 100m),
            (Guid.NewGuid(), 1, 200m)
        });

        // Act
        order.DecreaseItemQuantity(_bookId, 2);

        // Assert
        Assert.Single(order.OrderItems);
        Assert.DoesNotContain(
            order.OrderItems,
            x => x.BookId == _bookId);

        Assert.Equal(200m, order.TotalPrice);
    }

    [Fact]
    public void DecreaseItemQuantity_ShouldThrow_WhenRemovingLastItem()
    {
        // Arrange
        var order = CreateOrder();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => order.DecreaseItemQuantity(_bookId, 1));

        Assert.Single(order.OrderItems);
        Assert.Equal(100m, order.TotalPrice);
    }

    private Order CreateOrder()
    {
        return Order.Create(new[]
        {
            (_bookId, 1, 100m)
        });
    }
}
