using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Orders.Commands.CreateOrder;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using NSubstitute;

namespace BookStore.Application.UnitTests.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandlerTest
{
    private readonly Guid _customerId = Guid.NewGuid();
    private readonly IOrderRepository _orderRepositoryMock;
    private readonly IStockItemRepository _stockItemRepositoryMock;
    private readonly IBookRepository _bookRepositoryMock;
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTest()
    {
        _orderRepositoryMock = Substitute.For<IOrderRepository>();
        _stockItemRepositoryMock = Substitute.For<IStockItemRepository>();
        _bookRepositoryMock = Substitute.For<IBookRepository>();
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();

        _handler = new CreateOrderCommandHandler(
            _orderRepositoryMock,
            _stockItemRepositoryMock,
            _bookRepositoryMock,
            _unitOfWorkMock);
    }

    [Fact]
    public async Task Handle_WhenValidOrder_ShouldCreateOrderWithBackendPriceDecreaseStockAndSave()
    {
        // Arrange
        var backendPrice = 499m;
        var initialStock = 10;
        var orderedQuantity = 2;

        var book = Book.Create(
            new Title("Dune"),
            new Author("Frank", "Herbert"),
            new Isbn("0441172717"),
            new Money(backendPrice, "CZK"));

        var stockItem = StockItem.Create(book.Id, initialStock);

        _bookRepositoryMock
            .GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new List<Book> { book });

        _stockItemRepositoryMock
            .GetByBookIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new List<StockItem> { stockItem });

        var command = new CreateOrderCommand(_customerId, new List<CreateOrderItemDto>
        {
            new(book.Id, orderedQuantity)
        });

        // Act
        var resultOrderId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, resultOrderId);
        Assert.Equal(initialStock - orderedQuantity, stockItem.Quantity);

        await _orderRepositoryMock.Received(1).AddAsync(
            Arg.Is<Order>(o => o.CustomerId == _customerId &&
                               o.OrderItems.Any(i =>
                                   i.BookId == book.Id &&
                                   i.UnitPrice == backendPrice &&
                                   i.Quantity == orderedQuantity)),
            Arg.Any<CancellationToken>());

        await _unitOfWorkMock.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenBookNotFound_ShouldThrowInvalidOperationExceptionAndNotSave()
    {
        // Arrange
        var missingBookId = Guid.NewGuid();

        _bookRepositoryMock
            .GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new List<Book>());

        _stockItemRepositoryMock
            .GetByBookIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new List<StockItem>());

        var command = new CreateOrderCommand(_customerId, new List<CreateOrderItemDto>
        {
            new(missingBookId, 1)
        });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(command, CancellationToken.None));

        Assert.Contains(missingBookId.ToString(), exception.Message);
        await _orderRepositoryMock.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
        await _unitOfWorkMock.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenStockItemNotFound_ShouldThrowInvalidOperationExceptionAndNotSave()
    {
        // Arrange
        var book = Book.Create(
            new Title("Dune"),
            new Author("Frank", "Herbert"),
            new Isbn("0441172717"),
            new Money(300m, "CZK"));

        _bookRepositoryMock
            .GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new List<Book> { book });

        _stockItemRepositoryMock
            .GetByBookIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new List<StockItem>());

        var command = new CreateOrderCommand(_customerId, new List<CreateOrderItemDto>
        {
            new(book.Id, 1)
        });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handler.Handle(command, CancellationToken.None));

        Assert.Contains(book.Id.ToString(), exception.Message);
        await _orderRepositoryMock.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
        await _unitOfWorkMock.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}