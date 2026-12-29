using FluentValidation;

namespace BookStore.Application.Carts.Queries.GetCartByCustomerIdQuery;

public class GetCartByCustomerIdQueryValidator : AbstractValidator<GetCartByCustomerIdQuery>
{
    public GetCartByCustomerIdQueryValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Id cannot be empty.");
    }
}