namespace BookStore.Application.Orders.Commands.CreateOrder;

public record CreateOrderItemDto(
    Guid BookId,
    int Quantity,
    decimal UnitPrice
);