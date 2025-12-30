using Library.Api.Entities;

namespace Library.Api.Repositories.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id);
    Task<List<Book>> SearchAsync(string? title, string? author, string? keywords);
    Task<Book> AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Book book);
}
