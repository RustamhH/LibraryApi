namespace LibraryApi.Models;

public enum LoanStatus
{
    Active,
    Returned,
    Overdue
}

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int BorrowerId { get; set; }
    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;
    public string? Notes { get; set; }

    // Navigation
    public Book Book { get; set; } = null!;
    public Borrower Borrower { get; set; } = null!;

    // Computed helper
    public bool IsOverdue =>
        Status == LoanStatus.Active && DateTime.UtcNow > DueDate;

    public int? DaysOverdue =>
        IsOverdue ? (int)(DateTime.UtcNow - DueDate).TotalDays : null;
}
