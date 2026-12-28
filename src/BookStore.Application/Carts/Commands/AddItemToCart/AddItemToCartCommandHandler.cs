using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Carts.Commands.AddItemToCart;

public class AddItemToCartCommandHandler : IRequestHandler<AddItemToCartCommand, Guid>
{
    private readonly ICartRepository _cartRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IUnitOfWork _unitOfWork;


    public AddItemToCartCommandHandler(ICartRepository cartRepository, IStockItemRepository stockItemRepository,
        IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);


        var existingQuantity = cart?.CartItems
            .FirstOrDefault(x => x.BookId == request.BookId)?.Quantity ?? 0;

        var requestedTotalQuantity = existingQuantity + request.Quantity;

        var stockItem = await _stockItemRepository.GetByBookIdAsync(request.BookId, cancellationToken);

        if (stockItem is null || stockItem.Quantity < requestedTotalQuantity)
        {
            throw new InvalidOperationException(
                $"Not enough books in stock. Available: {stockItem?.Quantity ?? 0}, requested total: {requestedTotalQuantity}.");
        }

        if (cart is null)
        {
            cart = Cart.Create(request.CustomerId);
            await _cartRepository.AddAsync(cart, cancellationToken);
        }

        cart.AddItem(request.BookId, request.Quantity);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return cart.Id;
    }
}