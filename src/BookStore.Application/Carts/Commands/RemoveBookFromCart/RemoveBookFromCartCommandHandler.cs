using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.Carts.Commands.RemoveBookFromCart;

public class RemoveBookFromCartCommandHandler : IRequestHandler<RemoveBookFromCartCommand, bool>
{
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveBookFromCartCommandHandler(ICartRepository cartRepository, IUnitOfWork unitOfWork)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(RemoveBookFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        if (cart == null)
        {
            return false;
        }

        cart.RemoveItem(request.BookId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}