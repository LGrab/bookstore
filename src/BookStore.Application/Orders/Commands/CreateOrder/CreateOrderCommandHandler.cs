using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(IOrderRepository orderRepository, IStockItemRepository stockItemRepository,
        IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _stockItemRepository = stockItemRepository;
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var bookIds = request.Items.Select(x => x.BookId).Distinct().ToList();

        var books = await _bookRepository.GetByIdsAsync(bookIds, ct);
        var stockItems = await _stockItemRepository.GetByBookIdsAsync(bookIds, ct);

        var booksById = books.ToDictionary(x => x.Id);
        var stockItemsByBookId = stockItems.ToDictionary(x => x.BookId);

        var orderItems = new List<(Guid BookId, int Quantity, decimal UnitPrice)>();

        foreach (var item in request.Items)
        {
            if (!booksById.TryGetValue(item.BookId, out var book))
            {
                throw new InvalidOperationException($"Book with ID '{item.BookId}' was not found.");
            }

            if (!stockItemsByBookId.TryGetValue(item.BookId, out var stockItem))
            {
                throw new InvalidOperationException($"Stock item for book ID '{item.BookId}' was not found.");
            }

            stockItem.DecreaseQuantity(item.Quantity);

            orderItems.Add((item.BookId, item.Quantity, book.Price.Amount));
        }

        var order = Order.Create(request.CustomerId, orderItems);

        await _orderRepository.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return order.Id;
    }
}