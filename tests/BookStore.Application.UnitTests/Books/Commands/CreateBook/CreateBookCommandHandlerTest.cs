using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Books.Commands.CreateBook;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using NSubstitute;

namespace BookStore.Application.UnitTests.Books.Commands.CreateBook;

public class CreateBookCommandHandlerTest
{
    private readonly IBookRepository _bookRepositoryMock;
    private readonly IStockItemRepository _stockItemRepositoryMock;
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly CreateBookCommandHandler _handler;

    public CreateBookCommandHandlerTest()
    {
        _bookRepositoryMock = Substitute.For<IBookRepository>();
        _stockItemRepositoryMock = Substitute.For<IStockItemRepository>();
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();

        _handler = new CreateBookCommandHandler(_bookRepositoryMock, _stockItemRepositoryMock,  _unitOfWorkMock);
    }
    
    private static CreateBookCommand CreateValidCommand()
    {
        return new CreateBookCommand(
            Title: "Duna",
            AuthorFirstName: "Frank",
            AuthorLastName: "Herbert",
            Isbn: "0441172717",
            StockQuantity: 10,
            Price: 499m,
            Currency: "CZK");
    }

    [Fact]
    public async Task Handle_WhenIsbnDoesNotExist_ShouldAddBookAndSaveChanges()
    {
        var request = CreateValidCommand();

        _bookRepositoryMock
            .ExistsByIsbnAsync(Arg.Any<Isbn>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var resultId = await _handler.Handle(request, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, resultId);

        await _bookRepositoryMock.Received(1).AddAsync(
            Arg.Is<Book>(b => b.Id == resultId && b.Title.Value == request.Title),
            Arg.Any<CancellationToken>());
        
        await _stockItemRepositoryMock.Received(1).AddAsync(
            Arg.Is<StockItem>(s => s.BookId == resultId && s.Quantity == request.StockQuantity),
            Arg.Any<CancellationToken>());

        await _unitOfWorkMock.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenIsbnAlreadyExists_ShouldThrowInvalidOperationExceptionAndNotSave()
    {
        var request = CreateValidCommand();

        _bookRepositoryMock
            .ExistsByIsbnAsync(Arg.Any<Isbn>(), Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(request, CancellationToken.None));

        await _bookRepositoryMock.DidNotReceive().AddAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>());
        await _stockItemRepositoryMock.DidNotReceive().AddAsync(Arg.Any<StockItem>(), Arg.Any<CancellationToken>());
        await _unitOfWorkMock.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}