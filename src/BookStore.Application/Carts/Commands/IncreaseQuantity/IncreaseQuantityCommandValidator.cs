using FluentValidation;

namespace BookStore.Application.Carts.Commands.IncreaseQuantity;

public class IncreaseQuantityCommandValidator : AbstractValidator<IncreaseQuantityCommand>
{
    public IncreaseQuantityCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required.");

        RuleFor(x => x.BookId)
            .NotEmpty()
            .WithMessage("Book ID is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.");
    }
}