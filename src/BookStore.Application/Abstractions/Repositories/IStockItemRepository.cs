using BookStore.Domain.Entities;

namespace BookStore.Application.Abstractions.Repositories;

public interface IStockItemRepository
{
    Task<StockItem?> GetByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);

    Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default);

    void Remove(StockItem stockItem);
}