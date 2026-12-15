using FluentValidation;

namespace BookStore.Application.StockItems.Queries.GetStockItemByBookId;

public class GetStockItemByBookIdQueryValidator : AbstractValidator<GetStockItemByBookIdQuery>
{
    public GetStockItemByBookIdQueryValidator()
    {
        RuleFor(x => x.BookId)
            .NotEmpty()
            .WithMessage("Book Id cannot be empty");
    }
}