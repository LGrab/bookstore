using MediatR;

namespace BookStore.Application.StockItems.Commands.AddStockQuantity;

public record AddStockQuantityCommand(
    Guid BookId,
    int Quantity
    ) : IRequest<bool>;