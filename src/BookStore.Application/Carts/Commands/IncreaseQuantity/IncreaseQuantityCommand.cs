using MediatR;

namespace BookStore.Application.Carts.Commands.IncreaseQuantity;

public record IncreaseQuantityCommand(
    Guid CustomerId,
    Guid BookId,
    int Quantity)
    : IRequest<bool>;