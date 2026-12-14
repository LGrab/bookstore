using BookStore.Application.StockItems.Commands.AddStockQuantity;
using FluentValidation.TestHelper;

namespace BookStore.Application.UnitTests.StockItems.Commands.AddStockQuantity;

public class AddStockQuantityCommandValidatorTest
{
    private readonly AddStockQuantityCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenCommandISValid_ShouldNotHaveAnyErrors()
    {
        var command = CreateValidCommand();

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenBookIdIsEmpty_ShouldHaveValidationError()
    {
        var command = CreateValidCommand() with { BookId = Guid.Empty };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BookId)
            .WithErrorMessage("Book ID cannot be empty");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_WhenQuantityIsZeroOrLess_ShouldHaveValidationError(int invalidQuantity)
    {
        var command = CreateValidCommand() with { Quantity = invalidQuantity };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Quantity)
            .WithErrorMessage("Quantity must be greater than 0");
    }

    private AddStockQuantityCommand CreateValidCommand()
    {
        return new AddStockQuantityCommand(
            BookId: Guid.NewGuid(),
            Quantity: 5
        );
    }
}