using System.ComponentModel.DataAnnotations;
using LibraryApi.Models;

namespace LibraryApi.DTOs;

// ─── Book DTOs ────────────────────────────────────────────────────────────────

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public bool IsAvailable => AvailableCopies > 0;
    public DateTime CreatedAt { get; set; }
}

public class CreateBookDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 1)]
    public string Author { get; set; } = string.Empty;

    [Required, RegularExpression(@"^(?:ISBN(?:-1[03])?:? )?(?=[0-9X]{10}$|(?=(?:[0-9]+[- ]){3})[- 0-9X]{13}$|97[89][0-9]{10}$|(?=(?:[0-9]+[- ]){4})[- 0-9]{17}$)(?:97[89][- ]?)?[0-9]{1,5}[- ]?[0-9]+[- ]?[0-9]+[- ]?[0-9X]$", ErrorMessage = "Invalid ISBN format")]
    public string ISBN { get; set; } = string.Empty;

    [StringLength(80)]
    public string Genre { get; set; } = string.Empty;

    [Range(1450, 2100)]
    public int PublishedYear { get; set; }

    [Range(1, 100)]
    public int TotalCopies { get; set; } = 1;
}

public class UpdateBookDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 1)]
    public string Author { get; set; } = string.Empty;

    [StringLength(80)]
    public string Genre { get; set; } = string.Empty;

    [Range(1450, 2100)]
    public int PublishedYear { get; set; }

    [Range(1, 100)]
    public int TotalCopies { get; set; }
}

// ─── Borrower DTOs ────────────────────────────────────────────────────────────

public class BorrowerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public DateTime MemberSince { get; set; }
    public bool IsActive { get; set; }
    public int ActiveLoansCount { get; set; }
}

public class CreateBorrowerDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;
}

public class UpdateBorrowerDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

// ─── Loan DTOs ────────────────────────────────────────────────────────────────

public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string BookISBN { get; set; } = string.Empty;
    public int BorrowerId { get; set; }
    public string BorrowerName { get; set; } = string.Empty;
    public string BorrowerEmail { get; set; } = string.Empty;
    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsOverdue { get; set; }
    public int? DaysOverdue { get; set; }
    public string? Notes { get; set; }
}

public class CreateLoanDto
{
    [Required]
    public int BookId { get; set; }

    [Required]
    public int BorrowerId { get; set; }

    /// <summary>Loan duration in days. Defaults to 14.</summary>
    [Range(1, 90)]
    public int LoanDurationDays { get; set; } = 14;

    [StringLength(500)]
    public string? Notes { get; set; }
}

public class ReturnLoanDto
{
    [StringLength(500)]
    public string? Notes { get; set; }
}

// ─── Shared / Paged response ──────────────────────────────────────────────────

public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}
