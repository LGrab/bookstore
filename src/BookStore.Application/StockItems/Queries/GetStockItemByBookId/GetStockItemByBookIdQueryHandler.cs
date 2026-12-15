using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.StockItems.Queries.GetStockItemByBookId;

public class GetStockItemByBookIdQueryHandler : IRequestHandler<GetStockItemByBookIdQuery, StockItemDto?>
{
    private readonly IStockItemRepository _stockItemRepository;

    public GetStockItemByBookIdQueryHandler(IStockItemRepository stockItemRepository)
    {
        _stockItemRepository = stockItemRepository;
    }

    public async Task<StockItemDto?> Handle(GetStockItemByBookIdQuery request, CancellationToken cancellationToken)
    {
        var stockItem = await _stockItemRepository.GetByBookIdAsync(request.BookId, cancellationToken);

        if (stockItem == null)
        {
            return null;
        }

        return new StockItemDto(
            stockItem.Id,
            stockItem.BookId,
            stockItem.Quantity
        );
    }
}