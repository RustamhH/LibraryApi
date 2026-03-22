namespace LibraryApi.Models;

public class Borrower
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string MembershipNumber { get; set; } = string.Empty;
    public DateTime MemberSince { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
