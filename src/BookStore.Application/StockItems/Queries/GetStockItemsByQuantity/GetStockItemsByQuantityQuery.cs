using BookStore.Application.StockItems.DTOs;
using MediatR;

namespace BookStore.Application.StockItems.Queries.GetStockItemsByQuantity;

public record GetStockItemsByQuantityQuery(int Quantity) : IRequest<StockItemsByQuantityDto>;