using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(IOrderRepository orderRepository, IStockItemRepository stockItemRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var orderItemsData = request.Items.Select(i => (i.BookId, i.Quantity, i.UnitPrice)).ToList();

        foreach (var item in orderItemsData)
        {
            var stockItem = await _stockItemRepository.GetByBookIdAsync(item.BookId, ct);
            if (stockItem == null)
            {
                throw new InvalidOperationException($"Stock item for book ID '{item.BookId}' was not found.");
            }

            stockItem.DecreaseQuantity(item.Quantity);
        }

        var order = Order.Create(orderItemsData);

        await _orderRepository.AddAsync(order, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return order.Id;
    }
}