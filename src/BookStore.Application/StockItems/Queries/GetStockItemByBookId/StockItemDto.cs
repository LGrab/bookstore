namespace BookStore.Application.StockItems.Queries.GetStockItemByBookId;

public record StockItemDto(
    Guid Id,
    Guid BookId,
    int Quantity
);