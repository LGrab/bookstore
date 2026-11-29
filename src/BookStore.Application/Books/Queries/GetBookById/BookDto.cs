namespace BookStore.Application.Books.Queries.GetBookById;

public sealed record BookDto(
    Guid BookId,
    string Title,
    string AuthorFirstName,
    string AuthorLastName,
    string Isbn,
    decimal Price,
    string Currency
);