using BookStore.Domain.Entities;

namespace BookStore.Domain.UnitTests.Entities;

public class CartTest
{
    private readonly Guid _customerId = Guid.NewGuid();
    private readonly Guid _bookId = Guid.NewGuid();

    [Fact]
    public void Create_ShouldCreateCart_WhenGivenValidInput()
    {
        //Act
        var cart = Cart.Create(_customerId);

        //Assert
        Assert.NotEqual(Guid.Empty, cart.Id);
        Assert.Equal(_customerId, cart.CustomerId);
        Assert.Empty(cart.CartItems);
    }

    [Fact]
    public void Create_ShouldThrowArgumentException_WhenCustomerIdIsEmpty()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Cart.Create(Guid.Empty));
    }

    [Fact]
    public void AddItem_ShouldAddNewItem_WhenBookIsNotInCart()
    {
        // Arrange
        var cart = CreateCart();

        // Act
        cart.AddItem(_bookId, 2);

        // Assert
        var item = Assert.Single(cart.CartItems);
        Assert.NotEmpty(cart.CartItems);
        Assert.Equal(cart.Id, item.CartId);
        Assert.Equal(_bookId, item.BookId);
        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public void AddItem_ShouldIncreaseQuantity_WhenBookAlreadyExistsInCart()
    {
        //Arrange
        var cart = CreateCart();
        cart.AddItem(_bookId, 2);

        //Act
        cart.AddItem(_bookId, 3);

        //Assert
        var item = Assert.Single(cart.CartItems);
        Assert.Equal(5, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsZeroOrNegative(int invalidQuantity)
    {
        var cart = CreateCart();

        //Act and Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => cart.AddItem(_bookId, invalidQuantity));
    }


    [Fact]
    public void AddItem_ShouldThrowArgumentException_WhenBookIdIsEmpty()
    {
        // Arrange
        var cart = CreateCart();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => cart.AddItem(Guid.Empty, 1));
    }

    [Fact]
    public void RemoveItem_ShouldRemoveItem_WhenBookExistsInCart()
    {
        //Arrange
        var cart = CreateCart();
        cart.AddItem(_bookId, 2);

        //Act
        cart.RemoveItem(_bookId);

        //Assert
        Assert.Empty(cart.CartItems);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenBookIsNotInCart()
    {
        // Arrange
        var cart = CreateCart();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => cart.RemoveItem(_bookId));
    }

    [Fact]
    public void IncreaseQuantity_ShouldIncreaseItemQuantity_WhenBookExistsInCart()
    {
        //Arrange
        var cart = CreateCart();
        cart.AddItem(_bookId, 2);

        //Act
        cart.IncreaseQuantity(_bookId, 3);

        //Assert
        var item = Assert.Single(cart.CartItems);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void IncreaseQuantity_ShouldThrowInvalidOperationException_WhenBookIsNotInCart()
    {
        // Arrange
        var cart = CreateCart();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => cart.IncreaseQuantity(_bookId, 1));
    }

    [Fact]
    public void DecreaseQuantity_ShouldDecreaseItemQuantity_WhenRemainingQuantityIsPositive()
    {
        // Arrange
        var cart = CreateCart();
        cart.AddItem(_bookId, 5);

        // Act
        cart.DecreaseQuantity(_bookId, 2);

        // Assert
        var item = Assert.Single(cart.CartItems);
        Assert.Equal(3, item.Quantity);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    public void DecreaseQuantity_ShouldRemoveItem_WhenQuantityBecomesZeroOrNegative(int quantityToSubtract)
    {
        // Arrange
        var cart = CreateCart();
        cart.AddItem(_bookId, 5);

        // Act
        cart.DecreaseQuantity(_bookId, quantityToSubtract);

        // Assert
        Assert.Empty(cart.CartItems);
    }

    [Fact]
    public void DecreaseQuantity_ShouldThrowInvalidOperationException_WhenBookIsNotInCart()
    {
        // Arrange
        var cart = CreateCart();

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() => cart.DecreaseQuantity(_bookId, 1));
    }

    [Fact]
    public void Clear_ShouldRemoveAllItemsFromCart()
    {
        // Arrange
        var cart = CreateCart();
        cart.AddItem(_bookId, 2);
        cart.AddItem(Guid.NewGuid(), 1);

        // Act
        cart.Clear();

        // Assert
        Assert.Empty(cart.CartItems);
    }
    private Cart CreateCart()
    {
        return Cart.Create(_customerId);
    }
}