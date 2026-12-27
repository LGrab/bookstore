using BookStore.Domain.Entities;

namespace BookStore.Domain.UnitTests.Entities;

public class CartItemTest
{
    private readonly Guid _cartId = Guid.NewGuid();
    private readonly Guid _bookId = Guid.NewGuid();

    [Fact]
    public void Create_ShouldCreateCartItem_WhenValidArgumentsAreProvided()
    {
        var item = CartItem.Create(_cartId, _bookId, 3);

        //Assert
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(_cartId, item.CartId);
        Assert.Equal(_bookId, item.BookId);
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void Create_ShouldThrowArgumentException_WhenCartIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => CartItem.Create(Guid.Empty, _bookId, 3));
    }


    [Fact]
    public void Create_ShouldThrowArgumentException_WhenBookIdIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => CartItem.Create(_cartId, Guid.Empty, 3));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Create_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZeroOrNegative(int invalidQuantity)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => CartItem.Create(_cartId, _bookId, invalidQuantity));
    }

    [Fact]
    public void IncreaseQuantity_ShouldAddQuantity_WhenValidQuantityIsProvided()
    {
        // Arrange
        var item = CreateCartItem(2);

        // Act
        item.IncreaseQuantity(4);

        // Assert
        Assert.Equal(6, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void IncreaseQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZeroOrNegative(
        int invalidQuantity)
    {
        // Arrange
        var item = CreateCartItem(2);

        // Act Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => item.IncreaseQuantity(invalidQuantity));
    }

    [Fact]
    public void IncreaseQuantity_ShouldThrowOverflowException_WhenQuantityExceedsIntMaxValue()
    {
        // Arrange
        var item = CreateCartItem(int.MaxValue);

        // Act Assert
        Assert.Throws<OverflowException>(() => item.IncreaseQuantity(1));
    }

    [Fact]
    public void DecreaseQuantity_ShouldSubtractQuantity_WhenRemainingQuantityIsPositive()
    {
        // Arrange
        var item = CreateCartItem(5);

        // Act
        item.DecreaseQuantity(2);

        // Assert
        Assert.Equal(3, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void DecreaseQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZeroOrNegative(
        int invalidQuantity)
    {
        // Arrange
        var item = CreateCartItem(5);

        // Act  Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => item.DecreaseQuantity(invalidQuantity));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    public void DecreaseQuantity_ShouldThrowInvalidOperationException_WhenQuantityIsEqualOrGreaterThanCurrent(
        int quantityToSubtract)
    {
        // Arrange
        var item = CreateCartItem(5);

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => item.DecreaseQuantity(quantityToSubtract));
    }

    private CartItem CreateCartItem(int quantity = 1)
    {
        return CartItem.Create(_cartId, _bookId, quantity);
    }
}