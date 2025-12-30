using Library.Api.DTO.Books;
using Library.Api.Entities;

namespace Library.Api.Services.Interfaces;

public interface IBookService
{
    Task<List<Book>> GetAllAsync(string? title, string? author, string? keywords);
    Task<Book?> GetByIdAsync(int id);
    Task<Book> CreateAsync(BookCreateDto dto);
    Task UpdateAsync(int id, BookUpdateDto dto);
    Task DeleteAsync(int id);
}
