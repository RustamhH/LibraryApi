using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _service;

    public LoansController(ILoanService service) => _service = service;

    /// <summary>
    /// Get all loans. Supports filtering by status, borrowerId, and bookId.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] int? borrowerId,
        [FromQuery] int? bookId)
    {
        LoanStatus? loanStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<LoanStatus>(status, ignoreCase: true, out var parsed))
                return BadRequest(new { message = $"Invalid status '{status}'. Valid values: Active, Returned, Overdue." });
            loanStatus = parsed;
        }

        var loans = await _service.GetAllAsync(loanStatus, borrowerId, bookId);
        return Ok(loans);
    }

    /// <summary>Get a single loan by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanDto>> GetById(int id)
    {
        var loan = await _service.GetByIdAsync(id);
        return loan is null ? NotFound(new { message = $"Loan {id} not found." }) : Ok(loan);
    }

    /// <summary>Get all currently overdue loans.</summary>
    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetOverdue()
    {
        var loans = await _service.GetOverdueAsync();
        return Ok(loans);
    }

    /// <summary>Create a new loan (borrow a book).</summary>
    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create([FromBody] CreateLoanDto dto)
    {
        var (loan, error) = await _service.CreateAsync(dto);

        if (error is not null)
            return UnprocessableEntity(new { message = error });

        return CreatedAtAction(nameof(GetById), new { id = loan!.Id }, loan);
    }

    /// <summary>Return a borrowed book.</summary>
    [HttpPatch("{id:int}/return")]
    public async Task<ActionResult<LoanDto>> Return(int id, [FromBody] ReturnLoanDto dto)
    {
        var (loan, error) = await _service.ReturnAsync(id, dto);

        if (loan is null && error is not null)
        {
            if (error.Contains("not found"))
                return NotFound(new { message = error });
            return Conflict(new { message = error });
        }

        return Ok(loan);
    }
}
