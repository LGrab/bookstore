using BookStore.Application.StockItems.Queries.GetStockItemByBookId;
using FluentValidation.TestHelper;

namespace BookStore.Application.UnitTests.StockItems.Queries.GetStockItemByBookId;

public class QetStockItemByBookIdQueryValidatorTest
{
    private readonly GetStockItemByBookIdQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenQueryIsValid_ShouldNotHaveAnyValidationErrors()
    {
        var query = CreateValidQuery();

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenBookIdIsEmpty_ShouldHaveValidationError()
    {
        var query = CreateValidQuery() with { BookId = Guid.Empty };

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.BookId)
            .WithErrorMessage("Book Id cannot be empty");
    }

    private GetStockItemByBookIdQuery CreateValidQuery()
    {
        return new GetStockItemByBookIdQuery(
            BookId: Guid.NewGuid()
        );
    }
}