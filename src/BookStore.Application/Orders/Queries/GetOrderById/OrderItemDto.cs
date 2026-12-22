namespace BookStore.Application.Orders.Queries.GetOrderById;

public record OrderItemDto(
    Guid Id,
    Guid BookId,
    int Quantity,
    decimal UnitPrice
);