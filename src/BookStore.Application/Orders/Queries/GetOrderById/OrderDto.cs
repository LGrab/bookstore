namespace BookStore.Application.Orders.Queries.GetOrderById;

public record OrderDto(
    Guid OrderId,
    DateTime CreatedAt,
    decimal TotalPrice,
    IReadOnlyCollection<OrderItemDto> Items);