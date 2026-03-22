using LibraryApi.DTOs;
using LibraryApi.Models;

namespace LibraryApi.Services.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllAsync(bool? availableOnly, string? genre, string? search);
    Task<BookDto?> GetByIdAsync(int id);
    Task<BookDto> CreateAsync(CreateBookDto dto);
    Task<BookDto?> UpdateAsync(int id, UpdateBookDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IBorrowerService
{
    Task<IEnumerable<BorrowerDto>> GetAllAsync(bool? activeOnly);
    Task<BorrowerDto?> GetByIdAsync(int id);
    Task<IEnumerable<LoanDto>> GetLoanHistoryAsync(int id);
    Task<BorrowerDto> CreateAsync(CreateBorrowerDto dto);
    Task<BorrowerDto?> UpdateAsync(int id, UpdateBorrowerDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllAsync(LoanStatus? status, int? borrowerId, int? bookId);
    Task<LoanDto?> GetByIdAsync(int id);
    Task<IEnumerable<LoanDto>> GetOverdueAsync();
    Task<(LoanDto? loan, string? error)> CreateAsync(CreateLoanDto dto);
    Task<(LoanDto? loan, string? error)> ReturnAsync(int id, ReturnLoanDto dto);
}
