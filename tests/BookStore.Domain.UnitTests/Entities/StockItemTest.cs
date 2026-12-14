using BookStore.Domain.Entities;

namespace BookStore.Domain.UnitTests.Entities;

public class StockItemTest
{
    private readonly Guid _validBookId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidParameters_ShouldReturnStockItem()
    {
        int initialQuantity = 10;

        var stockItem = StockItem.Create(_validBookId, initialQuantity);

        Assert.NotNull(stockItem);
        Assert.NotEqual(Guid.Empty, stockItem.Id);
        Assert.Equal(_validBookId, stockItem.BookId);
        Assert.Equal(initialQuantity, stockItem.Quantity);
    }
    
    [Fact]
    public void Create_WithEmptyBookId_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => StockItem.Create(Guid.Empty, 5));
    }

    [Fact]
    public void Create_WithNegativeQuantity_ShouldThrowArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StockItem.Create(_validBookId, -1));
    }

    [Fact]
    public void AddQuantity_WithValidQuantity_ShouldIncreaseTotalQuantity()
    {
        var stockItem = StockItem.Create(_validBookId, 10);

        stockItem.AddQuantity(5);

        Assert.Equal(15, stockItem.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void AddQuantity_WithZeroOrNegativeQuantity_ShouldThrowArgumentOutOfRangeException(int invalidQuantity)
    {
        var stockItem = StockItem.Create(_validBookId, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => stockItem.AddQuantity(invalidQuantity));
    }

    [Fact]
    public void RemoveQuantity_WithValidQuantity_ShouldDecreaseTotalQuantity()
    {
        var stockItem = StockItem.Create(_validBookId, 10);

        stockItem.DecreaseQuantity(4);

        Assert.Equal(6, stockItem.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void RemoveQuantity_WithZeroOrNegativeQuantity_ShouldThrowArgumentOutOfRangeException(int invalidQuantity)
    {
        var stockItem = StockItem.Create(_validBookId, 10);

        Assert.Throws<ArgumentOutOfRangeException>(() => stockItem.DecreaseQuantity(invalidQuantity));
    }

    [Fact]
    public void RemoveQuantity_WhenQuantityToRemoveIsGreaterThanStock_ShouldThrowInvalidOperationException()
    {
        var stockItem = StockItem.Create(_validBookId, 5);

        var exception = Assert.Throws<InvalidOperationException>(() => stockItem.DecreaseQuantity(6));
        Assert.Equal("Not enough books in stock.", exception.Message);
    }

}