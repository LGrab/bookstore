using MediatR;

namespace BookStore.Application.Books.Queries.GetBookById;

public sealed record GetBookByIdQuery(Guid Id) : IRequest<BookDto?>;