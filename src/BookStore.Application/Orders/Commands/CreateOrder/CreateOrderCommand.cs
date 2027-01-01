using MediatR;

namespace BookStore.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    Guid CustomerId,
    IReadOnlyCollection<CreateOrderItemDto> Items
) : IRequest<Guid>;