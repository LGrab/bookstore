using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.Carts.DTOs;
using MediatR;
using KeyNotFoundException = System.Collections.Generic.KeyNotFoundException;

namespace BookStore.Application.Carts.Queries.GetCartByCustomerIdQuery;

public class GetCartByCustomerIdQueryHandler : IRequestHandler<GetCartByCustomerIdQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IBookRepository _bookRepository;

    public GetCartByCustomerIdQueryHandler(ICartRepository cartRepository, IBookRepository bookRepository)
    {
        _cartRepository = cartRepository;
        _bookRepository = bookRepository;
    }

    public async Task<CartDto> Handle(Queries.GetCartByCustomerIdQuery.GetCartByCustomerIdQuery request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);

        if (cart == null)
        {
            throw new KeyNotFoundException($"Cart with customer Id {request.CustomerId} was not found");
        }

        if (cart.CartItems.Count == 0)
        {
            return new CartDto
            (
                CartId: cart.Id,
                CustomerId: cart.CustomerId,
                CartItems: [],
                TotalPrice: 0m
            );
        }

        var bookIds = cart.CartItems.Select(x => x.BookId).Distinct();
        var books = await _bookRepository.GetByIdsAsync(bookIds, cancellationToken);
        var bookDictionary = books.ToDictionary(x => x.Id);

        var cartItemDtos = new List<CartItemDto>();
        decimal totalPrice = 0m;

        foreach (var item in cart.CartItems)
        {
            if (!bookDictionary.TryGetValue(item.BookId, out var book))
            {
                continue;
            }

            totalPrice += book.Price.Amount * item.Quantity;

            cartItemDtos.Add(new CartItemDto(
                Title: book.Title.Value,
                AuthorFirstName: book.Author.FirstName,
                AuthorLastName: book.Author.LastName,
                Quantity: item.Quantity,
                UnitPrice: book.Price.Amount));
        }

        return new CartDto(
            CartId: cart.Id,
            CustomerId: cart.CustomerId,
            CartItems: cartItemDtos,
            TotalPrice: totalPrice);
    }
}