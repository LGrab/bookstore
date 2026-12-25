namespace BookStore.Application.StockItems.DTOs;

public record StockItemsByQuantityDto(
    IReadOnlyList<StockItemsInfoDto> Items
);