using FluentValidation;

namespace BookStore.Application.Books.Commands.PatchBook;

public class PatchBookCommandValidator : AbstractValidator<PatchBookCommand>
{
    public PatchBookCommandValidator()
    {
        RuleFor(x => x.BookId)
            .NotEmpty()
            .WithMessage("Book Id cannot be empty");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title cannot be empty")
            .MaximumLength(200)
            .WithMessage("Title cannot be more than 200 characters")
            .When(x => x.Title is not null);

        RuleFor(x => x.AuthorFirstName)
            .NotEmpty()
            .WithMessage("Author first name cannot be empty.")
            .MaximumLength(100)
            .When(x => x.AuthorFirstName is not null);

        RuleFor(x => x.AuthorLastName)
            .NotEmpty()
            .WithMessage("Author last name cannot be empty.")
            .MaximumLength(100)
            .When(x => x.AuthorLastName is not null);

        RuleFor(x => x.PriceAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price cannot be negative.")
            .When(x => x.PriceAmount is not null);

        RuleFor(x => x.PriceCurrency)
            .NotEmpty()
            .Length(3)
            .WithMessage("Currency must contain exactly 3 characters.")
            .When(x => x.PriceCurrency is not null);
    }
}