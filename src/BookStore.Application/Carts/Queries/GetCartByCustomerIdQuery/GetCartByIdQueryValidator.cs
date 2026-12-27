using FluentValidation;

namespace BookStore.Application.Carts.Queries.GetCartByCustomerIdQuery;

public class GetCartByIdQueryValidator : AbstractValidator<GetCartByCustomerIdQuery>
{
    public GetCartByIdQueryValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Id cannot be empty.");
    }
}