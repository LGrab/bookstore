using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.Books.Queries;

public sealed class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, BookDto>
{
    private readonly IBookRepository _bookRepository;

    public GetBookByIdQueryHandler(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<BookDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);

        if (book == null)
        {
            throw new KeyNotFoundException($"Book with Id {request.BookId} was not found");
        }

        return new BookDto(
            book.Id,
            book.Title.Value,
            book.Author.FirstName,
            book.Author.LastName,
            book.Isbn.Value,
            book.Price.Amount,
            book.Price.Currency
        );
    }
}