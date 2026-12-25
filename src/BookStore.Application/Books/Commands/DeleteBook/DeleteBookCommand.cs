using MediatR;

namespace BookStore.Application.Books.Commands.DeleteBook;

public record DeleteBookCommand(Guid BookId) : IRequest<bool>;