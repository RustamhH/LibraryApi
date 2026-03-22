using AutoMapper;
using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Repositories.Interfaces;
using LibraryApi.Services.Interfaces;

namespace LibraryApi.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;
    private readonly IMapper _mapper;

    public BookService(IBookRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookDto>> GetAllAsync(bool? availableOnly, string? genre, string? search)
    {
        var books = await _repo.GetAllAsync(availableOnly, genre, search);
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var book = await _repo.GetByIdAsync(id);
        return book is null ? null : _mapper.Map<BookDto>(book);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto)
    {
        var book = _mapper.Map<Book>(dto);
        var created = await _repo.CreateAsync(book);
        return _mapper.Map<BookDto>(created);
    }

    public async Task<BookDto?> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book is null) return null;

        // Adjust available copies proportionally when total changes
        var delta = dto.TotalCopies - book.TotalCopies;
        _mapper.Map(dto, book);
        book.AvailableCopies = Math.Max(0, book.AvailableCopies + delta);

        var updated = await _repo.UpdateAsync(book);
        return _mapper.Map<BookDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book is null) return false;

        // Guard: cannot delete a book that has active loans
        if (book.Loans.Any(l => l.Status == LoanStatus.Active))
            throw new InvalidOperationException("Cannot delete a book with active loans.");

        await _repo.DeleteAsync(book);
        return true;
    }
}
