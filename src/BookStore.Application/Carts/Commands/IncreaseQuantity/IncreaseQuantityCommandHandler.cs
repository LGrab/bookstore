using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.Carts.Commands.IncreaseQuantity;

public class IncreaseQuantityCommandHandler : IRequestHandler<IncreaseQuantityCommand, bool>
{
    private readonly ICartRepository _cartRepository;
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IUnitOfWork _unitOfWork;


    public IncreaseQuantityCommandHandler(ICartRepository cartRepository, IStockItemRepository stockItemRepository,
        IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(IncreaseQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        if (cart is null)
        {
            return false;
        }

        var existingItem = cart.CartItems.FirstOrDefault(x => x.BookId == request.BookId);

        if (existingItem is null)
        {
            throw new InvalidOperationException("Book is not in the shopping cart.");
        }

        var stockItem = await _stockItemRepository.GetByBookIdAsync(request.BookId, cancellationToken);

        var requestedTotalQuantity = existingItem.Quantity + request.Quantity;

        if (stockItem is null || stockItem.Quantity < requestedTotalQuantity)
        {
            throw new InvalidOperationException(
                $"Not enough books in stock. Available: {stockItem?.Quantity ?? 0}, requested total: {requestedTotalQuantity}.");
        }

        cart.IncreaseQuantity(request.BookId, request.Quantity);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}