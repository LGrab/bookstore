using BookStore.Application.Abstractions.Repositories;
using BookStore.Application.StockItems.DTOs;
using MediatR;

namespace BookStore.Application.StockItems.Queries.GetStockItemsByQuantity;

public class
    GetStockItemsByQuantityQueryHandler : IRequestHandler<GetStockItemsByQuantityQuery, StockItemsByQuantityDto>
{
    private readonly IStockItemRepository _stockItemRepository;
    private readonly IBookRepository _bookRepository;

    public GetStockItemsByQuantityQueryHandler(IStockItemRepository stockItemRepository, IBookRepository bookRepository)
    {
        _stockItemRepository = stockItemRepository;
        _bookRepository = bookRepository;
    }

    public async Task<StockItemsByQuantityDto> Handle(GetStockItemsByQuantityQuery request,
        CancellationToken cancellationToken)
    {
        var stockItems = await _stockItemRepository.GetItemsByQuantity(request.Quantity, cancellationToken);

        if (stockItems.Count == 0)
        {
            return new StockItemsByQuantityDto(new List<StockItemsInfoDto>());
        }

        var books = await _bookRepository.GetByIdsAsync(stockItems.Select(s => s.BookId).ToList(), cancellationToken);

        var booksById = books.ToDictionary(x => x.Id);

        var items = stockItems
            .Where(x => booksById.ContainsKey(x.BookId))
            .Select(stockItem =>
            {
                //using dictionary key
                var book = booksById[stockItem.BookId];

                return new StockItemsInfoDto(
                    book.Title.Value,
                    book.Author.FirstName,
                    book.Author.LastName,
                    stockItem.Quantity);
            })
            .ToList();

        return new StockItemsByQuantityDto(items);
    }
}