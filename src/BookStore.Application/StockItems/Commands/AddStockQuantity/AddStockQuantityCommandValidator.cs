using FluentValidation;

namespace BookStore.Application.StockItems.Commands.AddStockQuantity;

public class AddStockQuantityCommandValidator : AbstractValidator<AddStockQuantityCommand>
{
    public AddStockQuantityCommandValidator()
    {
        RuleFor(x => x.BookId)
            .NotEmpty()
            .WithMessage("Book ID cannot be empty");
        
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }
}