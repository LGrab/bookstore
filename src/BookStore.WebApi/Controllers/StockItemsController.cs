using BookStore.Application.StockItems;
using BookStore.Application.StockItems.Commands.AddStockQuantity;
using BookStore.Application.StockItems.Commands.DecreaseStockQuantity;
using BookStore.Application.StockItems.DTOs;
using BookStore.Application.StockItems.Queries.GetStockItemByBookId;
using BookStore.Application.StockItems.Queries.GetStockItemsByQuantity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockItemsController : ControllerBase
{
    private readonly ISender _sender;

    public StockItemsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{bookId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StockItemDto>> GetByBookId([FromRoute]Guid bookId, CancellationToken ct)
    {
        var stockItemDto = await _sender.Send(new GetStockItemByBookIdQuery(bookId),ct);

        if (stockItemDto == null)
        {
            return NotFound();
        }

        return Ok(stockItemDto);
    }


    [HttpPost("add-quantity/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddQuantity([FromRoute] Guid id, [FromBody] AddStockQuantityCommand command,
        CancellationToken ct)
    {
        if (id != command.BookId)
        {
            return BadRequest("Book ID mismatch.");
        }

        var result = await _sender.Send(command, ct);

        return result
            ? NoContent()
            : NotFound();
    }

    [HttpPost("decrease-quantity/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DecreaseQuantity([FromRoute] Guid id,
        [FromBody] DecreaseStockQuantityCommand command, CancellationToken ct)
    {
        if (id != command.BookId)
        {
            return BadRequest("Book ID mismatch.");
        }

        var result = await _sender.Send(command, ct);

        return result
            ? NoContent()
            : NotFound();
    }

    [HttpGet("by-minimum-quantity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<StockItemsByQuantityDto>> GetItemsByQuantity([FromQuery] int minimumQuantity, CancellationToken ct)
    {
        var stockItems = await _sender.Send(new GetStockItemsByQuantityQuery(minimumQuantity), ct);
        
        return Ok(stockItems);
    }
    
}