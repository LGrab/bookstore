using BookStore.Application.Books.Commands.UpdateBook;
using FluentValidation.TestHelper;

namespace BookStore.Application.UnitTests.Books.Commands.UpdateBook;

public class UpdateBookCommandValidatorTest
{
    private readonly UpdateBookCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyValidationErrors()
    {
        var command = CreateValidCommand();
        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenBookIdIsEmpty_ShouldHaveValidationError()
    {
        var command = CreateValidCommand(bookId: Guid.Empty);
        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BookId)
            .WithErrorMessage("Book Id cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenTitleIsEmpty_ShouldHaveValidationError(string? invalidTitle)
    {
        var command = CreateValidCommand(title: invalidTitle!);
        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title is required.");
    }

    [Fact]
    public void Validate_WhenTitleExceedsMaxLength_ShouldHaveValidationError()
    {
        var longTitle = new string('a', 201);
        var command = CreateValidCommand(title: longTitle);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("Title cannot be longer than 200 characters.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenAuthorFirstNameIsEmpty_ShouldHaveValidationError(string? invalidFirstName)
    {
        var command = CreateValidCommand(authorFirstName: invalidFirstName!);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.AuthorFirstName)
            .WithErrorMessage("Author first name is required.");
    }

    [Fact]
    public void Validate_WhenAuthorFirstNameExceedsMaxLength_ShouldHaveValidationError()
    {
        var longName = new string('a', 101);
        var command = CreateValidCommand(authorFirstName: longName);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.AuthorFirstName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenAuthorLastNameIsEmpty_ShouldHaveValidationError(string? invalidLastName)
    {
        var command = CreateValidCommand(authorLastName: invalidLastName!);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.AuthorLastName)
            .WithErrorMessage("Author last name is required.");
    }

    [Fact]
    public void Validate_WhenAuthorLastNameExceedsMaxLength_ShouldHaveValidationError()
    {
        var longName = new string('a', 101);
        var command = CreateValidCommand(authorLastName: longName);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.AuthorLastName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WhenIsbnIsEmpty_ShouldHaveValidationError(string? invalidIsbn)
    {
        var command = CreateValidCommand(isbn: invalidIsbn!);
        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Isbn)
            .WithErrorMessage("Isbn is required.");
    }

    [Theory]
    [InlineData("123456789")] // 9 chars
    [InlineData("12345678901")] // 11 chars
    public void Validate_WhenIsbnLengthIsNot10_ShouldHaveValidationError(string invalidIsbn)
    {
        var command = CreateValidCommand(isbn: invalidIsbn);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Isbn)
            .WithErrorMessage("Isbn10 has to be 10 characters long.");
    }

    [Fact]
    public void Validate_WhenPriceIsNegative_ShouldHaveValidationError()
    {
        var command = CreateValidCommand(price: -0.01m);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Price)
            .WithErrorMessage("Price cannot be negative.");
    }

    [Fact]
    public void Validate_WhenPriceIsZero_ShouldNotHaveValidationError()
    {
        var command = CreateValidCommand(price: 0m);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Price);
    }

    [Theory]
    [InlineData("")]
    [InlineData("CZ")]
    [InlineData("CZKK")]
    public void Validate_WhenCurrencyLengthIsNot3_ShouldHaveValidationError(string invalidCurrency)
    {
        var command = CreateValidCommand(currency: invalidCurrency);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Currency)
            .WithErrorMessage("Currency must contain exactly 3 characters.");
    }

    private static UpdateBookCommand CreateValidCommand(
        Guid? bookId = null,
        string title = "Duna",
        string authorFirstName = "Frank",
        string authorLastName = "Herbert",
        string isbn = "0441172717",
        decimal price = 499m,
        string currency = "CZK") =>
        new(bookId ?? Guid.NewGuid(), title, authorFirstName, authorLastName, isbn, price, currency);
}