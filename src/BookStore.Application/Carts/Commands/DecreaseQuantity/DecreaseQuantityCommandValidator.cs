using FluentValidation;

namespace BookStore.Application.Carts.Commands.DecreaseQuantity;

public class DecreaseQuantityCommandValidator : AbstractValidator<DecreaseQuantityCommand>
{
    public DecreaseQuantityCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required.");

        RuleFor(x => x.BookId)
            .NotEmpty()
            .WithMessage("Book ID is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }
}