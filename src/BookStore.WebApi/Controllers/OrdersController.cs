using BookStore.Application.Orders.Commands.CreateOrder;
using BookStore.Application.Orders.DTOs;
using BookStore.Application.Orders.Queries.GetOrderById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    public OrdersController(ISender sender)
    {
        _sender = sender;
    }


    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var orders = await _sender.Send(new GetOrderByIdQuery(id), ct);

        return Ok(orders);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> CreateOrder([FromBody] CreateOrderCommand command, CancellationToken ct)
    {
        var orderId = await _sender.Send(command, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = orderId },
            orderId
        );
    }
}