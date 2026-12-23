using BookStore.Application.Orders.Queries.GetOrderById;

namespace BookStore.Application.Orders.DTOs;

public record OrderDto(
    Guid OrderId,
    DateTime CreatedAt,
    decimal TotalPrice,
    IReadOnlyCollection<OrderItemDto> Items);