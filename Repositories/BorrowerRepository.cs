using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories;

public class BorrowerRepository : IBorrowerRepository
{
    private readonly LibraryDbContext _db;

    public BorrowerRepository(LibraryDbContext db) => _db = db;

    public async Task<IEnumerable<Borrower>> GetAllAsync(bool? activeOnly = null)
    {
        var query = _db.Borrowers.Include(b => b.Loans).AsQueryable();

        if (activeOnly == true)
            query = query.Where(b => b.IsActive);

        return await query.OrderBy(b => b.FullName).ToListAsync();
    }

    public async Task<Borrower?> GetByIdAsync(int id, bool includeLoans = false)
    {
        var query = _db.Borrowers.AsQueryable();
        if (includeLoans)
            query = query.Include(b => b.Loans).ThenInclude(l => l.Book);
        return await query.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Borrower?> GetByEmailAsync(string email) =>
        await _db.Borrowers.FirstOrDefaultAsync(b => b.Email.ToLower() == email.ToLower());

    public async Task<Borrower> CreateAsync(Borrower borrower)
    {
        _db.Borrowers.Add(borrower);
        await _db.SaveChangesAsync();
        return borrower;
    }

    public async Task<Borrower> UpdateAsync(Borrower borrower)
    {
        _db.Borrowers.Update(borrower);
        await _db.SaveChangesAsync();
        return borrower;
    }

    public async Task DeleteAsync(Borrower borrower)
    {
        _db.Borrowers.Remove(borrower);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id) =>
        await _db.Borrowers.AnyAsync(b => b.Id == id);

    public async Task<int> GetNextMembershipNumberAsync()
    {
        // Extracts the numeric part of the last membership number
        var last = await _db.Borrowers
            .OrderByDescending(b => b.Id)
            .Select(b => b.MembershipNumber)
            .FirstOrDefaultAsync();

        if (last is null) return 1;
        var numStr = last.Replace("LIB-", "");
        return int.TryParse(numStr, out var num) ? num + 1 : 1;
    }
}
