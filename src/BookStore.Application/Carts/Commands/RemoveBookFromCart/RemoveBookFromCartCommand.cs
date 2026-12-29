using MediatR;

namespace BookStore.Application.Carts.Commands.RemoveBookFromCart;

public record RemoveBookFromCartCommand(
    Guid CustomerId,
    Guid BookId
) : IRequest<bool>;