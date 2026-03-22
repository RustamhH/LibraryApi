using LibraryApi.Models;

namespace LibraryApi.Repositories.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync(bool? availableOnly = null, string? genre = null, string? search = null);
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetByISBNAsync(string isbn);
    Task<Book> CreateAsync(Book book);
    Task<Book> UpdateAsync(Book book);
    Task DeleteAsync(Book book);
    Task<bool> ExistsAsync(int id);
}

public interface IBorrowerRepository
{
    Task<IEnumerable<Borrower>> GetAllAsync(bool? activeOnly = null);
    Task<Borrower?> GetByIdAsync(int id, bool includeLoans = false);
    Task<Borrower?> GetByEmailAsync(string email);
    Task<Borrower> CreateAsync(Borrower borrower);
    Task<Borrower> UpdateAsync(Borrower borrower);
    Task DeleteAsync(Borrower borrower);
    Task<bool> ExistsAsync(int id);
    Task<int> GetNextMembershipNumberAsync();
}

public interface ILoanRepository
{
    Task<IEnumerable<Loan>> GetAllAsync(LoanStatus? status = null, int? borrowerId = null, int? bookId = null);
    Task<Loan?> GetByIdAsync(int id);
    Task<IEnumerable<Loan>> GetByBorrowerIdAsync(int borrowerId);
    Task<IEnumerable<Loan>> GetOverdueAsync();
    Task<bool> HasActiveLoanForBookAsync(int borrowerId, int bookId);
    Task<Loan> CreateAsync(Loan loan);
    Task<Loan> UpdateAsync(Loan loan);
}
