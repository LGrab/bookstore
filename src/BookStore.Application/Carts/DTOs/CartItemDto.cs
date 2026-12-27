namespace BookStore.Application.Carts.DTOs;

public record CartItemDto(
    string Title,
    string AuthorFirstName,
    string AuthorLastName,
    int Quantity,
    decimal UnitPrice
);