using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Orders.DTOs;
using MediatR;

namespace BookStore.Application.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);

        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID '{request.Id}' was not found.");
        }

        return new OrderDto(
            order.Id,
            order.CreatedAt,
            order.TotalPrice,
            order.OrderItems.Select(item => new OrderItemDto(
                item.Id,
                item.BookId,
                item.Quantity,
                item.UnitPrice
            )).ToList()
        );
    }
}