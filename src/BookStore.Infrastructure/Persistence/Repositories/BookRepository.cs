using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Books.Queries.GetBookById;
using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _dbContext;

    public BookRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Book?> GetByIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .FirstOrDefaultAsync(book => book.Id == bookId, cancellationToken);
    }

    public async Task<List<Book>> GetByIdsAsync(IEnumerable<Guid> bookIds,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .Where(book => bookIds.Contains(book.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByIsbnAsync(Isbn isbn, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .AnyAsync(book => book.Isbn == isbn, cancellationToken);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _dbContext.Books.AddAsync(book, cancellationToken);
    }

    public async Task<(List<BookDto> books, int totalCount)> GetPagedBooksAsync(string? title, string? firstName,
        string? lastName, decimal? minPrice, decimal? maxPrice,
        int skip, int take, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(b => b.Title.Value.Contains(title));
        }

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            query = query.Where(b => b.Author.FirstName.Contains(firstName));
        }

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            query = query.Where(b => b.Author.LastName.Contains(lastName));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(b => b.Price.Amount >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(b => b.Price.Amount <= maxPrice.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var booksDto = await query
            .OrderBy(b => b.Title.Value)
            .Skip(skip)
            .Take(take)
            .Select(dto => new BookDto(
                dto.Id,
                dto.Title.Value,
                dto.Author.FirstName,
                dto.Author.LastName,
                dto.Isbn.Value,
                dto.Price.Amount,
                dto.Price.Currency
            )).ToListAsync(cancellationToken);

        return (booksDto, totalCount);
    }

    public void DeleteBook(Book book)
    {
        _dbContext.Books.Remove(book);
    }
}