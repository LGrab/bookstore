using FluentValidation;

namespace BookStore.Application.StockItems.Queries.GetStockItemsByQuantity;

public class GetStockItemsByQuantityQueryValidator : AbstractValidator<GetStockItemsByQuantityQuery>
{
    public GetStockItemsByQuantityQueryValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }
}