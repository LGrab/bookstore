using BookStore.Domain.Entities;
using BookStore.Domain.ValueObjects;

namespace BookStore.Domain.UnitTests.Entities;

public class BookTest
{
    private readonly Title _validTitle = new("Vražda v Orient expresu");
    private readonly Author _validAuthor = new("Agatha", "Christie");
    private readonly Isbn _validIsbn = new("0306406152");
    private readonly Money _validPrice = new(349m, "CZK");

    [Fact]
    public void Create_WithValidData_ShouldCreateNewBookWithId()
    {

        var book = Book.Create(_validTitle, _validAuthor, _validIsbn, _validPrice);

        Assert.NotEqual(Guid.Empty, book.Id);
        Assert.Equal(_validTitle, book.Title);
        Assert.Equal(_validAuthor, book.Author);
        Assert.Equal(_validIsbn, book.Isbn);
        Assert.Equal(_validPrice, book.Price);
    }
    
    [Fact]
    public void Create_Twice_ShouldGenerateDifferentIds()
    {
        var firstBook = Book.Create(
            _validTitle, _validAuthor, _validIsbn,  _validPrice);

        var secondBook = Book.Create(
            _validTitle, _validAuthor, _validIsbn,  _validPrice);

        Assert.NotEqual(firstBook.Id, secondBook.Id);
    }

    [Fact]
    public void Create_WithNullTitle_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Book.Create(null!, _validAuthor, _validIsbn, _validPrice));
    }

    [Fact]
    public void Create_WithNullAuthor_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Book.Create(_validTitle, null!, _validIsbn, _validPrice));
    }

    [Fact]
    public void Create_WithNullIsbn_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Book.Create(_validTitle, _validAuthor, null!, _validPrice));
    }

    [Fact]
    public void Create_WithNullPrice_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Book.Create(_validTitle, _validAuthor, _validIsbn, null!));
    }
}