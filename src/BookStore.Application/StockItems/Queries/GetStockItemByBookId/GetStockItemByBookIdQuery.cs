using MediatR;

namespace BookStore.Application.StockItems.Queries.GetStockItemByBookId;

public record GetStockItemByBookIdQuery(
    Guid BookId
) : IRequest<StockItemDto?>;