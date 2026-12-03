using FluentValidation;

namespace BookStore.Application.Books.Queries.GetPagedBooksQuery;

public class GetPagedBooksQueryValidator : AbstractValidator<GetPagedBooksQuery>
{
    public GetPagedBooksQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.MinPrice)
            .LessThanOrEqualTo(x => x.MaxPrice)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
            .WithMessage("MinPrice cannot be greater than MaxPrice.");
    }
}