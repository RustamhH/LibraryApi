using AutoMapper;
using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Repositories.Interfaces;
using LibraryApi.Services.Interfaces;

namespace LibraryApi.Services;

public class BorrowerService : IBorrowerService
{
    private readonly IBorrowerRepository _repo;
    private readonly IMapper _mapper;

    public BorrowerService(IBorrowerRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BorrowerDto>> GetAllAsync(bool? activeOnly)
    {
        var borrowers = await _repo.GetAllAsync(activeOnly);
        return _mapper.Map<IEnumerable<BorrowerDto>>(borrowers);
    }

    public async Task<BorrowerDto?> GetByIdAsync(int id)
    {
        var borrower = await _repo.GetByIdAsync(id, includeLoans: true);
        return borrower is null ? null : _mapper.Map<BorrowerDto>(borrower);
    }

    public async Task<IEnumerable<LoanDto>> GetLoanHistoryAsync(int id)
    {
        var borrower = await _repo.GetByIdAsync(id, includeLoans: true);
        if (borrower is null) return Enumerable.Empty<LoanDto>();
        return _mapper.Map<IEnumerable<LoanDto>>(borrower.Loans.OrderByDescending(l => l.BorrowedAt));
    }

    public async Task<BorrowerDto> CreateAsync(CreateBorrowerDto dto)
    {
        // Check email uniqueness
        var existing = await _repo.GetByEmailAsync(dto.Email);
        if (existing is not null)
            throw new InvalidOperationException($"Email '{dto.Email}' is already registered.");

        var borrower = _mapper.Map<Borrower>(dto);

        // Generate membership number
        var nextNum = await _repo.GetNextMembershipNumberAsync();
        borrower.MembershipNumber = $"LIB-{nextNum:D4}";

        var created = await _repo.CreateAsync(borrower);

        // Reload with loans navigation for accurate DTO mapping
        var reloaded = await _repo.GetByIdAsync(created.Id, includeLoans: true);
        return _mapper.Map<BorrowerDto>(reloaded!);
    }

    public async Task<BorrowerDto?> UpdateAsync(int id, UpdateBorrowerDto dto)
    {
        var borrower = await _repo.GetByIdAsync(id, includeLoans: true);
        if (borrower is null) return null;

        _mapper.Map(dto, borrower);
        var updated = await _repo.UpdateAsync(borrower);
        return _mapper.Map<BorrowerDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var borrower = await _repo.GetByIdAsync(id, includeLoans: true);
        if (borrower is null) return false;

        if (borrower.Loans.Any(l => l.Status == LoanStatus.Active))
            throw new InvalidOperationException("Cannot delete a borrower with active loans.");

        await _repo.DeleteAsync(borrower);
        return true;
    }
}
