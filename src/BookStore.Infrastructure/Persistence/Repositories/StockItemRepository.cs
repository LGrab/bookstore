using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Persistence.Repositories;

public class StockItemRepository : IStockItemRepository
{
    private readonly AppDbContext _context;

    public StockItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StockItem?> GetByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .Where(s => s.BookId == bookId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<StockItem>> GetByBookIdsAsync(IEnumerable<Guid> bookIds,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .Where(s => bookIds.Contains(s.BookId))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default)
    {
        await _context.StockItems.AddAsync(stockItem, cancellationToken);
    }

    public void Remove(StockItem stockItem)
    {
        _context.StockItems.Remove(stockItem);
    }

    public async Task<List<StockItem>> GetItemsByQuantity(int requestQuantity,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockItems
            .AsNoTracking()
            .Where(s => s.Quantity >= requestQuantity)
            .ToListAsync(cancellationToken);
    }
}