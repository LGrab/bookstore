using BookStore.Application.Books.Queries.GetBookById;
using BookStore.Application.Common;
using MediatR;

namespace BookStore.Application.Books.Queries.GetPagedBooksQuery;

public record GetPagedBooksQuery : IRequest<PagedList<BookDto>>
{
    public string? Title { get; init; }
    public string? AuthorsFirstName { get; init; }
    public string? AuthorsLastName { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public int Skip => (PageNumber - 1) * PageSize;
}