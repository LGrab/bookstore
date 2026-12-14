using MediatR;

namespace BookStore.Application.StockItems.Commands.DecreaseStockQuantity;

public record DecreaseStockQuantityCommand(
    Guid BookId,
    int Quantity
    ) : IRequest<bool>;