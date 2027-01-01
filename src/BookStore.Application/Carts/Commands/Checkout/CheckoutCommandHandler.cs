using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Carts.DTOs;
using BookStore.Domain.Entities;
using FluentValidation;
using MediatR;

namespace BookStore.Application.Carts.Commands.Checkout;

public class CheckoutCommandHandler : IRequestHandler<CheckoutCommand, CheckoutResponseDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CheckoutCommandHandler(ICartRepository cartRepository, IBookRepository bookRepository,
        IStockItemRepository stockItemRepository, IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _bookRepository = bookRepository;
        _stockItemRepository = stockItemRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CheckoutResponseDto> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);
        if (cart == null || cart.CartItems.Count == 0)
        {
            throw new InvalidOperationException("There is no cart or the cart is empty for this customer.");
        }

        var bookIds = cart.CartItems.Select(x => x.BookId).ToList();

        var stockItems = await _stockItemRepository.GetByBookIdsAsync(bookIds, cancellationToken);
        var stockItemsDictionary = stockItems.ToDictionary(x => x.BookId);

        var books = await _bookRepository.GetByIdsAsync(bookIds, cancellationToken);
        var booksDictionary = books.ToDictionary(x => x.Id);

        var orderItems = new List<(Guid BookId, int Quantity, decimal UnitPrice)>();

        foreach (var cartItem in cart.CartItems)
        {
            if (!stockItemsDictionary.TryGetValue(cartItem.BookId, out var stockItem))
            {
                throw new InvalidOperationException($"Stock item for book {cartItem.BookId} was not found.");
            }

            if (!booksDictionary.TryGetValue(cartItem.BookId, out var book))
            {
                throw new InvalidOperationException($"Book {cartItem.BookId} was not found.");
            }

            stockItem.DecreaseQuantity(cartItem.Quantity);

            orderItems.Add((cartItem.BookId, cartItem.Quantity, book.Price.Amount));
        }

        var order = Order.Create(cart.CustomerId, orderItems);

        await _orderRepository.AddAsync(order, cancellationToken);

        cart.Clear();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CheckoutResponseDto(
            OrderId: order.Id,
            CreatedAt: order.CreatedAt,
            TotalPrice: order.TotalPrice,
            Status: order.Status.ToString()
        );
    }
}