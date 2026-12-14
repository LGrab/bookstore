using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.StockItems.Commands.DecreaseStockQuantity;

public class DecreaseStockQuantityCommandHandler : IRequestHandler<DecreaseStockQuantityCommand, bool>
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DecreaseStockQuantityCommandHandler(IStockItemRepository stockItemRepository, IUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DecreaseStockQuantityCommand request, CancellationToken cancellationToken)
    {
        var stockItem = await _stockItemRepository.GetByBookIdAsync(request.BookId, cancellationToken);

        if (stockItem == null)
        {
            return false;
        }
        
        stockItem.DecreaseQuantity(request.Quantity);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return true;
    }
}