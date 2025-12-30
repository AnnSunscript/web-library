using Library.Api.DTO.Books;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _books;

    public BookService(IBookRepository books) => _books = books;

    public Task<List<Book>> GetAllAsync(string? title, string? author, string? keywords) =>
        _books.SearchAsync(title, author, keywords);

    public Task<Book?> GetByIdAsync(int id) => _books.GetByIdAsync(id);

    public async Task<Book> CreateAsync(BookCreateDto dto)
    {
        var currentYear = DateTime.UtcNow.Year;
        if (dto.Year < 1800 || dto.Year > currentYear)
            throw new ArgumentOutOfRangeException(nameof(dto.Year), $"Год должен быть в диапазоне 1800..{currentYear}");

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Year = dto.Year,
            Type = dto.Type,
            Format = dto.Format,
            Keywords = dto.Keywords,
            CategoryId = dto.CategoryId,
            FilePath = dto.FilePath
        };
        return await _books.AddAsync(book);
    }

    public async Task UpdateAsync(int id, BookUpdateDto dto)
    {
        var book = await _books.GetByIdAsync(id) ?? throw new KeyNotFoundException();
        var currentYear = DateTime.UtcNow.Year;
        if (dto.Year < 1800 || dto.Year > currentYear)
            throw new ArgumentOutOfRangeException(nameof(dto.Year), $"Год должен быть в диапазоне 1800..{currentYear}");

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Year = dto.Year;
        book.Type = dto.Type;
        book.Format = dto.Format;
        book.Keywords = dto.Keywords;
        book.CategoryId = dto.CategoryId;
        book.FilePath = dto.FilePath;

        await _books.UpdateAsync(book);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _books.GetByIdAsync(id) ?? throw new KeyNotFoundException();
        await _books.DeleteAsync(book);
    }
}

