namespace BookStore.Application.Carts.DTOs;

public record CartDto(
    Guid CartId,
    Guid CustomerId,
    IReadOnlyCollection<CartItemDto> CartItems,
    decimal TotalPrice
);