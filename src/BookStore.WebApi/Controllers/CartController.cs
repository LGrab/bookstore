using BookStore.Application.Carts.Commands.AddItemToCart;
using BookStore.Application.Carts.Commands.Checkout;
using BookStore.Application.Carts.Commands.ClearCart;
using BookStore.Application.Carts.Commands.DecreaseQuantity;
using BookStore.Application.Carts.Commands.IncreaseQuantity;
using BookStore.Application.Carts.Commands.RemoveBookFromCart;
using BookStore.Application.Carts.DTOs;
using BookStore.Application.Carts.Queries.GetCartByCustomerIdQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ISender _sender;

    public CartController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{customerId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<CartDto>> GetByCustomerId([FromRoute] Guid customerId, CancellationToken ct)
    {
        var cartDto = await _sender.Send(new GetCartByCustomerIdQuery(customerId), ct);

        return Ok(cartDto);
    }

    [HttpPost("{customerId:guid}/items")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> AddItem([FromRoute] Guid customerId,
        [FromBody] AddItemToCartCommand command, CancellationToken ct)
    {
        if (customerId != command.CustomerId)
        {
            return BadRequest("Ids do not match");
        }

        var cartId = await _sender.Send(command, ct);

        return CreatedAtAction(
            nameof(GetByCustomerId),
            new { customerId },
            cartId);
    }

    [HttpPost("{customerId:guid}/checkout")]
    [ProducesResponseType(typeof(CheckoutResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CheckoutResponseDto>> CheckoutCart([FromRoute] Guid customerId,
        CancellationToken ct)
    {
        var command = new CheckoutCommand(customerId);

        var result = await _sender.Send(command, ct);

        return Ok(result);
    }


    [HttpPatch("{customerId:guid}/increase-quantity")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IncreaseBookQuantity([FromRoute] Guid customerId,
        [FromBody] IncreaseQuantityCommand command, CancellationToken ct)
    {
        if (customerId != command.CustomerId)
        {
            return BadRequest("Ids do not match");
        }

        var updated = await _sender.Send(command, ct);

        return updated
            ? NoContent()
            : NotFound();
    }

    [HttpPatch("{customerId:guid}/decrease-quantity")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DecreaseBookQuantity([FromRoute] Guid customerId,
        [FromBody] DecreaseQuantityCommand command, CancellationToken ct)
    {
        if (customerId != command.CustomerId)
        {
            return BadRequest("Ids do not match");
        }

        var updated = await _sender.Send(command, ct);

        return updated
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{customerId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ClearCart([FromRoute] Guid customerId,
        CancellationToken ct)
    {
        var result = await _sender.Send(new ClearCartCommand(customerId), ct);

        return result
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{customerId:guid}/items/{bookId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem([FromRoute] Guid customerId, [FromRoute] Guid bookId,
        CancellationToken ct)
    {
        var result = await _sender.Send(new RemoveBookFromCartCommand(customerId, bookId), ct);

        return result
            ? NoContent()
            : NotFound();
    }
}