using BookStore.Application.Orders.DTOs;
using MediatR;

namespace BookStore.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;