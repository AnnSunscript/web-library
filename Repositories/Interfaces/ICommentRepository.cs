using Library.Api.Entities;

namespace Library.Api.Repositories.Interfaces;

public interface ICommentRepository
{
    Task<List<Comment>> GetByBookAsync(int bookId);
    Task<Comment> AddAsync(Comment comment);
}

