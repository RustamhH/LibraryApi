using LibraryApi.DTOs;
using LibraryApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BorrowersController : ControllerBase
{
    private readonly IBorrowerService _service;

    public BorrowersController(IBorrowerService service) => _service = service;

    /// <summary>Get all borrowers, optionally filtering by active status.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowerDto>>> GetAll([FromQuery] bool? active)
    {
        var borrowers = await _service.GetAllAsync(active);
        return Ok(borrowers);
    }

    /// <summary>Get a single borrower by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BorrowerDto>> GetById(int id)
    {
        var borrower = await _service.GetByIdAsync(id);
        return borrower is null ? NotFound(new { message = $"Borrower {id} not found." }) : Ok(borrower);
    }

    /// <summary>Get full loan history for a borrower.</summary>
    [HttpGet("{id:int}/loans")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetLoanHistory(int id)
    {
        var borrower = await _service.GetByIdAsync(id);
        if (borrower is null)
            return NotFound(new { message = $"Borrower {id} not found." });

        var history = await _service.GetLoanHistoryAsync(id);
        return Ok(history);
    }

    /// <summary>Register a new borrower.</summary>
    [HttpPost]
    public async Task<ActionResult<BorrowerDto>> Create([FromBody] CreateBorrowerDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Update borrower details.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BorrowerDto>> Update(int id, [FromBody] UpdateBorrowerDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound(new { message = $"Borrower {id} not found." }) : Ok(updated);
    }

    /// <summary>Delete a borrower (fails if active loans exist).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = $"Borrower {id} not found." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
