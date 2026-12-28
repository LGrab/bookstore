using MediatR;

namespace BookStore.Application.Carts.Commands.AddItemToCart;

public record AddItemToCartCommand(
    Guid CustomerId,
    Guid BookId,
    int Quantity
) : IRequest<Guid>;