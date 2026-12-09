using MediatR;

namespace BookStore.Application.Books.Commands.PatchBook;

public record PatchBookCommand(
    Guid BookId,
    string? Title,
    string? AuthorFirstName,
    string? AuthorLastName,
    decimal? PriceAmount,
    string? PriceCurrency
) : IRequest<bool>;