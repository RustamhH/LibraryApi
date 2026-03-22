using LibraryApi.DTOs;
using LibraryApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    public BooksController(IBookService service) => _service = service;

    /// <summary>Get all books with optional filters.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll(
        [FromQuery] bool? available,
        [FromQuery] string? genre,
        [FromQuery] string? search)
    {
        var books = await _service.GetAllAsync(available, genre, search);
        return Ok(books);
    }

    /// <summary>Get a book by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _service.GetByIdAsync(id);
        return book is null ? NotFound(new { message = $"Book {id} not found." }) : Ok(book);
    }

    /// <summary>Add a new book.</summary>
    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update book details (not ISBN).</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDto>> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound(new { message = $"Book {id} not found." }) : Ok(updated);
    }

    /// <summary>Delete a book (fails if active loans exist).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = $"Book {id} not found." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
