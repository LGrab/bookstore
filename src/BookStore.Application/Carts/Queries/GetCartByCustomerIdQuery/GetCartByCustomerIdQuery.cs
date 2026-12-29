using BookStore.Application.Carts.DTOs;
using MediatR;

namespace BookStore.Application.Carts.Queries.GetCartByCustomerIdQuery;

public record GetCartByCustomerIdQuery(Guid CustomerId) : IRequest<CartDto>;