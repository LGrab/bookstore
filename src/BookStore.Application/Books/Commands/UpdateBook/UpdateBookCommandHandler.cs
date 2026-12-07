using BookStore.Application.Abstractions.Repositories;
using BookStore.Domain.ValueObjects;
using MediatR;

namespace BookStore.Application.Books.Commands.UpdateBook;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, bool>
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);
        if (book == null)
        {
            return false;
        }

        var newTitle = new Title(request.Title);
        var newAuthorName = new Author(request.AuthorFirstName, request.AuthorLastName);
        var newIsbn = new Isbn(request.Isbn);
        var newPrice = new Money(request.Price, request.Currency);

        book.UpdateInformation(
            newTitle,
            newAuthorName,
            newIsbn,
            newPrice
        );

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}