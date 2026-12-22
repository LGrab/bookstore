namespace BookStore.Application.Orders.DTOs;

public record OrderItemDto(
    Guid Id,
    Guid BookId,
    int Quantity,
    decimal UnitPrice
);