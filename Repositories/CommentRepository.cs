using Library.Api.Data;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly LibraryDbContext _db;
    public CommentRepository(LibraryDbContext db) => _db = db;

    public Task<List<Comment>> GetByBookAsync(int bookId) =>
        _db.Comments
           .Include(c => c.User)
           .Include(c => c.Book)
           .Where(c => c.BookId == bookId)
           .OrderByDescending(c => c.CreatedAt)
           .ToListAsync();

    public async Task<Comment> AddAsync(Comment comment)
    {
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        return comment;
    }
}
