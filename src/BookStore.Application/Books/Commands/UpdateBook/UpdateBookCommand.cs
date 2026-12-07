using System.Windows.Input;
using MediatR;

namespace BookStore.Application.Books.Commands.UpdateBook;

public record UpdateBookCommand(
    Guid BookId,
    string Title,
    string AuthorFirstName,
    string AuthorLastName,
    string Isbn,
    decimal Price,
    string Currency
) : IRequest<bool>;