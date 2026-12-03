using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Books.Queries.GetBookById;
using BookStore.Application.Common;
using MediatR;

namespace BookStore.Application.Books.Queries.GetPagedBooksQuery;

public class GetPagedBooksQueryHandler : IRequestHandler<GetPagedBooksQuery, PagedList<BookDto>>
{
    private readonly IBookRepository _bookRepository;

    public GetPagedBooksQueryHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<PagedList<BookDto>> Handle(GetPagedBooksQuery request, CancellationToken cancellationToken)
    {
        var (books, totalCount) = await _bookRepository.GetPagedBooksAsync(
            request.Title,
            request.AuthorsFirstName,
            request.AuthorsLastName,
            request.MinPrice,
            request.MaxPrice,
            request.Skip,
            request.PageSize,
            cancellationToken
        );

        return new PagedList<BookDto>(books, request.PageNumber, request.PageSize, totalCount);
    }
}