using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.StockItems.Queries.GetStockItemByBookId;
using BookStore.Domain.Entities;
using NSubstitute;

namespace BookStore.Application.UnitTests.StockItems.Queries.GetStockItemByBookId;

public class GetStockItemByBookIdQueryHandlerTest
{
    private readonly IStockItemRepository _stockItemRepository = Substitute.For<IStockItemRepository>();
    private readonly GetStockItemByBookIdQueryHandler _handler;

    public GetStockItemByBookIdQueryHandlerTest()
    {
        _handler = new GetStockItemByBookIdQueryHandler(_stockItemRepository);
    }

    [Fact]
    public async Task Handle_WhenStockItemExists_ShouldReturnMappedDto()
    {
        var query = CreateValidQuery();
        var existingStockItem = StockItem.Create(query.BookId, 42);

        _stockItemRepository
            .GetByBookIdAsync(query.BookId, Arg.Any<CancellationToken>())
            .Returns(existingStockItem);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(existingStockItem.Id, result.Id);
        Assert.Equal(existingStockItem.BookId, result.BookId);
        Assert.Equal(42, result.Quantity);
    }

    [Fact]
    public async Task Handle_WhenStockItemDoesNotExist_ShouldReturnNull()
    {
        var query = CreateValidQuery();

        _stockItemRepository
            .GetByBookIdAsync(query.BookId, Arg.Any<CancellationToken>())
            .Returns((StockItem?)null);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Null(result);
    }

    private GetStockItemByBookIdQuery CreateValidQuery()
    {
        return new GetStockItemByBookIdQuery(
            BookId: Guid.NewGuid()
        );
    }
}