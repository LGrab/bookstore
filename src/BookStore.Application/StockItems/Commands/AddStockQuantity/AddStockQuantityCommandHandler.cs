using BookStore.Application.Abstractions.Repositories;
using MediatR;

namespace BookStore.Application.StockItems.Commands.AddStockQuantity;

public class AddStockQuantityCommandHandler : IRequestHandler<AddStockQuantityCommand, bool>
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddStockQuantityCommandHandler(IStockItemRepository stockItemRepository, IUnitOfWork unitOfWork)
    {
        _stockItemRepository = stockItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AddStockQuantityCommand request, CancellationToken cancellationToken)
    {
        var stockItem = await _stockItemRepository.GetByBookIdAsync(request.BookId, cancellationToken);

        if (stockItem == null)
        {
            return false;
        }

        stockItem.AddQuantity(request.Quantity);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}