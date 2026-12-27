using MediatR;

namespace BookStore.Application.Carts.Commands.ClearCart;

public record ClearCartCommand(Guid CustomerId) : IRequest<bool>;