namespace BookStore.Application.Carts.DTOs;

public record CheckoutResponseDto(
    Guid OrderId,
    DateTime CreatedAt,
    decimal TotalPrice,
    string Status);