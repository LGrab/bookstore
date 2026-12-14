using FluentValidation;

namespace BookStore.Application.StockItems.Commands.DecreaseStockQuantity;

public class DecreaseStockQuantityCommandValidator : AbstractValidator<DecreaseStockQuantityCommand>
{
    public DecreaseStockQuantityCommandValidator()
    {
        RuleFor(x => x.BookId)
            .NotEmpty()
            .WithMessage("Book ID cannot be empty");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }
}