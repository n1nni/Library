using Library.Application.Dtos;
using Library.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

/// <summary>
/// „თხელი“ კონტროლერი: HTTP → სერვისის გამოძახება → სტატუს კოდი.
/// აქ არ არის: if-ები ბიზნეს-წესებზე, try/catch, რეპოზიტორიასთან პირდაპირი მუშაობა.
/// </summary>
[ApiController]
[Route("api/authors")]
public sealed class AuthorsController(IAuthorService authors, IBookService books) : ControllerBase
{
    /// <summary>ყველა ავტორი (წიგნების რაოდენობით).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AuthorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuthorDto>>> GetAll(CancellationToken ct) =>
        Ok(await authors.GetAllAsync(ct));

    /// <summary>ერთი ავტორი.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AuthorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthorDto>> GetById(int id, CancellationToken ct) =>
        Ok(await authors.GetByIdAsync(id, ct));

    /// <summary>ავტორის წიგნები.</summary>
    [HttpGet("{id:int}/books")]
    [ProducesResponseType(typeof(IReadOnlyList<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<BookDto>>> GetBooks(int id, CancellationToken ct) =>
        Ok(await books.GetByAuthorAsync(id, ct));

    /// <summary>ახალი ავტორი.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(AuthorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthorDto>> Create(CreateAuthorRequest request, CancellationToken ct)
    {
        var created = await authors.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>ავტორის სრული განახლება.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateAuthorRequest request, CancellationToken ct)
    {
        await authors.UpdateAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>ავტორის წაშლა (მხოლოდ თუ წიგნები არ აქვს).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await authors.DeleteAsync(id, ct);
        return NoContent();
    }
}
