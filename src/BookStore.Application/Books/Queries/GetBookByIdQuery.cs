using MediatR;

namespace BookStore.Application.Books.Queries;

public sealed record GetBookByIdQuery(Guid BookId) : IRequest<BookDto>;