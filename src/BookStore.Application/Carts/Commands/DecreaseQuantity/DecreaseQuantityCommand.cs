using MediatR;

namespace BookStore.Application.Carts.Commands.DecreaseQuantity;

public record DecreaseQuantityCommand(
    Guid CustomerId,
    Guid BookId,
    int Quantity) : IRequest<bool>;