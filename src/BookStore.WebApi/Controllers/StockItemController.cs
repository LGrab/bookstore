using BookStore.Application.StockItems;
using BookStore.Application.StockItems.Commands.AddStockQuantity;
using BookStore.Application.StockItems.Commands.DecreaseStockQuantity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockItemController : ControllerBase
{
    private readonly ISender _sender;

    public StockItemController(ISender sender)
    {
        _sender = sender;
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
}