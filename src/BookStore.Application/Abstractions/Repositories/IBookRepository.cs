using BookStore.Application.Books.Queries.GetBookById;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;

namespace BookStore.Application.Abstractions.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task<List<Book>> GetByIdsAsync(IEnumerable<Guid> bookIds, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIsbnAsync(Isbn isbn, CancellationToken cancellationToken = default);
    Task AddAsync(Book book, CancellationToken cancellationToken = default);
    Task<(List<BookDto> books, int totalCount)> GetPagedBooksAsync(string? title, string? firstName, string? lastName,
        decimal? minPrice, decimal? maxPrice, int skip, int take, CancellationToken cancellationToken = default);
    public void DeleteBook(Book book);
}