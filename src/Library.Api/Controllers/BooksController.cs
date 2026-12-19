using Library.Application.Dtos;
using Library.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

/// <summary>„თხელი“ კონტროლერი წიგნებისთვის. ყველა წესი BookService-შია.</summary>
[ApiController]
[Route("api/books")]
public sealed class BooksController(IBookService books) : ControllerBase
{
    /// <summary>ყველა წიგნი. (დავალება 1: ფილტრი, დახარისხება, პაგინაცია)</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookDto>>> GetAll(CancellationToken ct) =>
        Ok(await books.GetAllAsync(ct));

    /// <summary>ერთი წიგნი.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken ct) =>
        Ok(await books.GetByIdAsync(id, ct));

    /// <summary>ახალი წიგნი.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookDto>> Create(CreateBookRequest request, CancellationToken ct)
    {
        var created = await books.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>წიგნის სრული განახლება.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdateBookRequest request, CancellationToken ct)
    {
        await books.UpdateAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>წიგნის წაშლა.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await books.DeleteAsync(id, ct);
        return NoContent();
    }
}
