using BookStore.Application.Books.Commands.CreateBook;
using BookStore.Application.Books.Commands.DeleteBook;
using BookStore.Application.Books.Commands.PatchBook;
using BookStore.Application.Books.Commands.UpdateBook;
using BookStore.Application.Books.Queries.GetBookById;
using BookStore.Application.Books.Queries.GetPagedBooksQuery;
using BookStore.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ISender _sender;

    public BooksController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var bookDto = await _sender.Send(new GetBookByIdQuery(id), ct);

        if (bookDto == null)
        {
            return NotFound();
        }

        return Ok(bookDto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedList<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedList<BookDto>>> SearchBooks([FromQuery] GetPagedBooksQuery query,
        CancellationToken ct)
    {
        var pagedList = await _sender.Send(query, ct);

        return Ok(pagedList);
    }


    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateBookCommand command, CancellationToken ct)
    {
        var bookId = await _sender.Send(command, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = bookId },
            bookId);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateBookCommand command,
        CancellationToken ct)
    {
        if (id != command.BookId)
        {
            return BadRequest("Ids do not match");
        }

        var result = await _sender.Send(command, ct);

        return result
            ? NoContent()
            : NotFound();
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Patch([FromRoute] Guid id, [FromBody] PatchBookCommand command,
        CancellationToken ct)
    {
        if (id != command.BookId)
        {
            return BadRequest("Ids do not match");
        }

        var result = await _sender.Send(command, ct);

        return result
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new DeleteBookCommand(id), ct);

        return result
            ? NoContent()
            : NotFound();
    }
}