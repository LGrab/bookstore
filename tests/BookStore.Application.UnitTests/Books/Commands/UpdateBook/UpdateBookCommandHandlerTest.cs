using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Books.Commands.UpdateBook;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using NSubstitute;

namespace BookStore.Application.UnitTests.Books.Commands.UpdateBook;

public class UpdateBookCommandHandlerTest
{
    private readonly IBookRepository _bookRepositoryMock;
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly UpdateBookCommandHandler _handler;

    public UpdateBookCommandHandlerTest()
    {
        _bookRepositoryMock = Substitute.For<IBookRepository>();
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();

        _handler = new UpdateBookCommandHandler(_bookRepositoryMock, _unitOfWorkMock);
    }

    [Fact]
    public async Task Handle_WhenBookDoesNotExist_ShouldReturnFalseAndNotSaveChanges()
    {
        var command = CreateUpdateBookCommand();
        _bookRepositoryMock
            .GetByIdAsync(command.BookId, Arg.Any<CancellationToken>())
            .Returns((Book?)null);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.False(result);
        await _unitOfWorkMock.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenBookExists_ShouldUpdateBookSaveChangesAndReturnTrue()
    {
        var command = CreateUpdateBookCommand();

        var existingBook = Book.Create(
            new Title("Old title"),
            new Author("Old First Name", "Old Last Name"),
            new Isbn("0306406152"),
            stockQuantity: 10,
            new Money(100m, "CZK")
        );

        _bookRepositoryMock
            .GetByIdAsync(command.BookId, Arg.Any<CancellationToken>())
            .Returns(existingBook);
        
        var result = await _handler.Handle(command, CancellationToken.None);
        
        Assert.True(result);
        Assert.Equal(new Title(command.Title), existingBook.Title);
        Assert.Equal(new Author(command.AuthorFirstName, command.AuthorLastName), existingBook.Author);
        Assert.Equal(new Isbn(command.Isbn), existingBook.Isbn);
        Assert.Equal(new Money(command.Price, command.Currency), existingBook.Price);
        Assert.Equal(10, existingBook.StockQuantity);

        await _unitOfWorkMock.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        

    }

    private static UpdateBookCommand CreateUpdateBookCommand()
    {
        return new UpdateBookCommand(
            BookId: Guid.NewGuid(),
            Title: "Duna",
            AuthorFirstName: "Frank",
            AuthorLastName: "Herbert",
            Isbn: "0441172717",
            Price: 499m,
            Currency: "CZK"
        );
    }
}