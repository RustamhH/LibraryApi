using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public LoanRepository(LibraryDbContext db) => _db = db;

    public async Task<IEnumerable<Loan>> GetAllAsync(LoanStatus? status = null, int? borrowerId = null, int? bookId = null)
    {
        var query = _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Borrower)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(l => l.Status == status.Value);

        if (borrowerId.HasValue)
            query = query.Where(l => l.BorrowerId == borrowerId.Value);

        if (bookId.HasValue)
            query = query.Where(l => l.BookId == bookId.Value);

        return await query.OrderByDescending(l => l.BorrowedAt).ToListAsync();
    }

    public async Task<Loan?> GetByIdAsync(int id) =>
        await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Borrower)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IEnumerable<Loan>> GetByBorrowerIdAsync(int borrowerId) =>
        await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Borrower)
            .Where(l => l.BorrowerId == borrowerId)
            .OrderByDescending(l => l.BorrowedAt)
            .ToListAsync();

    public async Task<IEnumerable<Loan>> GetOverdueAsync() =>
        await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Borrower)
            .Where(l => l.Status == LoanStatus.Active && DateTime.UtcNow > l.DueDate)
            .OrderBy(l => l.DueDate)
            .ToListAsync();

    public async Task<bool> HasActiveLoanForBookAsync(int borrowerId, int bookId) =>
        await _db.Loans.AnyAsync(l =>
            l.BorrowerId == borrowerId &&
            l.BookId == bookId &&
            l.Status == LoanStatus.Active);

    public async Task<Loan> CreateAsync(Loan loan)
    {
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan> UpdateAsync(Loan loan)
    {
        _db.Loans.Update(loan);
        await _db.SaveChangesAsync();
        return loan;
    }
}
