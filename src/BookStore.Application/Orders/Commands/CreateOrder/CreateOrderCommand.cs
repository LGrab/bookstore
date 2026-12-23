using MediatR;

namespace BookStore.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    IReadOnlyCollection<CreateOrderItemDto> Items
) : IRequest<Guid>;