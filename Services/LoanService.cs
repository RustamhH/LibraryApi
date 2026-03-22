using AutoMapper;
using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Repositories.Interfaces;
using LibraryApi.Services.Interfaces;

namespace LibraryApi.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepo;
    private readonly IBookRepository _bookRepo;
    private readonly IBorrowerRepository _borrowerRepo;
    private readonly IMapper _mapper;

    public LoanService(
        ILoanRepository loanRepo,
        IBookRepository bookRepo,
        IBorrowerRepository borrowerRepo,
        IMapper mapper)
    {
        _loanRepo = loanRepo;
        _bookRepo = bookRepo;
        _borrowerRepo = borrowerRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LoanDto>> GetAllAsync(LoanStatus? status, int? borrowerId, int? bookId)
    {
        var loans = await _loanRepo.GetAllAsync(status, borrowerId, bookId);

        // Refresh overdue status inline (no DB write needed for reads)
        foreach (var l in loans)
            if (l.Status == LoanStatus.Active && l.IsOverdue)
                l.Status = LoanStatus.Overdue;

        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<LoanDto?> GetByIdAsync(int id)
    {
        var loan = await _loanRepo.GetByIdAsync(id);
        return loan is null ? null : _mapper.Map<LoanDto>(loan);
    }

    public async Task<IEnumerable<LoanDto>> GetOverdueAsync()
    {
        var loans = await _loanRepo.GetOverdueAsync();
        return _mapper.Map<IEnumerable<LoanDto>>(loans);
    }

    public async Task<(LoanDto? loan, string? error)> CreateAsync(CreateLoanDto dto)
    {
        // 1. Validate book exists and has copies
        var book = await _bookRepo.GetByIdAsync(dto.BookId);
        if (book is null)
            return (null, $"Book with ID {dto.BookId} not found.");

        if (book.AvailableCopies <= 0)
            return (null, $"'{book.Title}' has no available copies.");

        // 2. Validate borrower exists and is active
        var borrower = await _borrowerRepo.GetByIdAsync(dto.BorrowerId);
        if (borrower is null)
            return (null, $"Borrower with ID {dto.BorrowerId} not found.");

        if (!borrower.IsActive)
            return (null, "Borrower account is inactive.");

        // 3. Prevent duplicate active loan for same book/borrower
        var hasDuplicate = await _loanRepo.HasActiveLoanForBookAsync(dto.BorrowerId, dto.BookId);
        if (hasDuplicate)
            return (null, "Borrower already has an active loan for this book.");

        // 4. Create loan
        var loan = new Loan
        {
            BookId = dto.BookId,
            BorrowerId = dto.BorrowerId,
            BorrowedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(dto.LoanDurationDays),
            Status = LoanStatus.Active,
            Notes = dto.Notes
        };

        // 5. Decrement available copies
        book.AvailableCopies--;
        await _bookRepo.UpdateAsync(book);

        var created = await _loanRepo.CreateAsync(loan);

        // Reload with navigation props for mapping
        var reloaded = await _loanRepo.GetByIdAsync(created.Id);
        return (_mapper.Map<LoanDto>(reloaded), null);
    }

    public async Task<(LoanDto? loan, string? error)> ReturnAsync(int id, ReturnLoanDto dto)
    {
        var loan = await _loanRepo.GetByIdAsync(id);
        if (loan is null)
            return (null, $"Loan with ID {id} not found.");

        if (loan.Status == LoanStatus.Returned)
            return (null, "This loan has already been returned.");

        var book = await _bookRepo.GetByIdAsync(loan.BookId);
        if (book is null)
            return (null, "Associated book not found.");

        // Mark returned
        loan.ReturnedAt = DateTime.UtcNow;
        loan.Status = LoanStatus.Returned;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
            loan.Notes = dto.Notes;

        // Restore available copy
        book.AvailableCopies = Math.Min(book.TotalCopies, book.AvailableCopies + 1);

        await _bookRepo.UpdateAsync(book);
        var updated = await _loanRepo.UpdateAsync(loan);

        return (_mapper.Map<LoanDto>(updated), null);
    }
}
