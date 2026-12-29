using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.Carts.Commands.DecreaseQuantity;

public class DecreaseQuantityCommandHandler : IRequestHandler<DecreaseQuantityCommand, bool>
{
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DecreaseQuantityCommandHandler(ICartRepository cartRepository, IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DecreaseQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        if (cart == null)
        {
            return false;
        }

        cart.DecreaseQuantity(request.BookId, request.Quantity);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}