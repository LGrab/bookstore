using FluentValidation;

namespace BookStore.Application.Carts.Commands.RemoveBookFromCart;

public class RemoveBookFromCartCommandValidator : AbstractValidator<RemoveBookFromCartCommand>
{
    public RemoveBookFromCartCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required.");

        RuleFor(v => v.BookId)
            .NotEmpty()
            .WithMessage("Book ID is required.");
    }
}