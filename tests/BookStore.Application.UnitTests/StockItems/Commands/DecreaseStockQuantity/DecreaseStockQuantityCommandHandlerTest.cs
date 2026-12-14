using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.StockItems.Commands.DecreaseStockQuantity;
using BookStore.Domain.Entities;
using NSubstitute;

namespace BookStore.Application.UnitTests.StockItems.Commands.DecreaseStockQuantity;

public class DecreaseStockQuantityCommandHandlerTests
{
    private readonly IStockItemRepository _stockItemRepository = Substitute.For<IStockItemRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly DecreaseStockQuantityCommandHandler _handler;

    public DecreaseStockQuantityCommandHandlerTests()
    {
        _handler = new DecreaseStockQuantityCommandHandler(_stockItemRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WhenStockItemExistsAndStockIsSufficient_ShouldDecreaseQuantityAndReturnTrue()
    {
        var command = CreateValidCommand();
        var existingStockItem = StockItem.Create(command.BookId, 10);

        _stockItemRepository
            .GetByBookIdAsync(command.BookId, Arg.Any<CancellationToken>())
            .Returns(existingStockItem);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result);
        Assert.Equal(5, existingStockItem.Quantity);

        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenStockItemDoesNotExist_ShouldReturnFalse()
    {
        var command = CreateValidCommand();

        _stockItemRepository
            .GetByBookIdAsync(command.BookId, Arg.Any<CancellationToken>())
            .Returns((StockItem?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result);

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private DecreaseStockQuantityCommand CreateValidCommand()
    {
        return new DecreaseStockQuantityCommand(
            BookId: Guid.NewGuid(),
            Quantity: 5
        );
    }
}
