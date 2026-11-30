using BookStore.Application.Abstractions.Repositories;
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

    public async Task<bool> ExistsByIsbnAsync(Isbn isbn, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .AnyAsync(book => book.Isbn == isbn, cancellationToken);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _dbContext.Books.AddAsync(book, cancellationToken);
    }
}