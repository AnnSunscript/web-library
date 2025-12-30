using Library.Api.Data;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;
    public BookRepository(LibraryDbContext db) => _db = db;

    public Task<Book?> GetByIdAsync(int id) =>
     _db.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);

    public Task<List<Book>> SearchAsync(string? title, string? author, string? keywords)
    {
        var q = _db.Books.Include(b => b.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            q = q.Where(b => b.Title.Contains(title));
        if (!string.IsNullOrWhiteSpace(author))
            q = q.Where(b => b.Author.Contains(author));
        if (!string.IsNullOrWhiteSpace(keywords))
            q = q.Where(b => b.Keywords != null && b.Keywords.Contains(keywords));

        return q.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<Book> AddAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task UpdateAsync(Book book)
    {
        _db.Books.Update(book);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Book book)
    {
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
    }
}
