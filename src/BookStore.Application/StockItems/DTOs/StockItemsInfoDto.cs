namespace BookStore.Application.StockItems.DTOs;

public record StockItemsInfoDto(
    string BookTitle,
    string AuthorFirstName,
    string AuthorLastName,
    int Quantity);