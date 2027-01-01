using BookStore.Application.Carts.DTOs;
using MediatR;

namespace BookStore.Application.Carts.Commands.Checkout;

public record CheckoutCommand(
    Guid CustomerId) : IRequest<CheckoutResponseDto>;