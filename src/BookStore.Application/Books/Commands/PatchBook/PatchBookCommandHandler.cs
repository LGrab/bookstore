using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.ValueObjects;
using MediatR;

namespace BookStore.Application.Books.Commands.PatchBook;

public class PatchBookCommandHandler : IRequestHandler<PatchBookCommand, bool>
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PatchBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(PatchBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);

        if (book == null)
        {
            return false;
        }

        if (request.Title != null)
        {
            var newTitle = new Title(request.Title);
            book.ChangeTitle(newTitle);
        }

        if (request.AuthorFirstName != null || request.AuthorLastName != null)
        {
            var newAuthor = new Author(
                request.AuthorFirstName ?? book.Author.FirstName,
                request.AuthorLastName ?? book.Author.LastName);

            book.ChangeAuthor(newAuthor);
        }

        if (request.PriceAmount != null || request.PriceCurrency != null)
        {
            var newPrice = new Money(
                request.PriceAmount ?? book.Price.Amount,
                request.PriceCurrency ?? book.Price.Currency
            );

            book.ChangePrice(newPrice);
        }
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}