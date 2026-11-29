using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Books.Commands.CreateBook;
using BookStore.Application.Books.Queries.GetBookById;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using NSubstitute;

namespace BookStore.Application.UnitTests.Books.Queries.GetBookById;

public class GetBookByIdQueryHandlerTest
{
    private readonly IBookRepository _bookRepositoryMock;
    private readonly GetBookByIdQueryHandler _handler;

    public GetBookByIdQueryHandlerTest()
    {
        _bookRepositoryMock = Substitute.For<IBookRepository>();
        _handler = new GetBookByIdQueryHandler(_bookRepositoryMock);
    }

    [Fact]
    public async Task Handle_WhenBookExists_ShouldReturnBookDto()
    {
        var book = Book.Create(
            title: new Title("Duna"),
            author: new Author("Frank", "Herbert"),
            isbn: new Isbn("0441172717"),
            10,
            price: new Money(499m, "CZK")
        );

        var query = new GetBookByIdQuery(book.Id);

        _bookRepositoryMock.GetByIdAsync(book.Id, Arg.Any<CancellationToken>())
            .Returns(book);

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(book.Id, result.BookId);
        Assert.Equal("Duna", result.Title);
        Assert.Equal("Frank", result.AuthorFirstName);
        Assert.Equal("Herbert", result.AuthorLastName);
        Assert.Equal("0441172717", result.Isbn);
        Assert.Equal(499m, result.Price);
        Assert.Equal("CZK", result.Currency);
    }

    [Fact]
    public async Task Handle_WhenBookDoesNotExist_ShouldThrowKeyNotFoundException()
    {
        var bookId = Guid.NewGuid();
        var query = new GetBookByIdQuery(bookId);

        _bookRepositoryMock.GetByIdAsync(bookId, Arg.Any<CancellationToken>())
            .Returns((Book?)null);

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _handler.Handle(query, CancellationToken.None));

        Assert.Contains(bookId.ToString(), exception.Message);
    }
}