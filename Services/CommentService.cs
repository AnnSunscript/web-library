using Library.Api.DTO.Comments;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _comments;
    private readonly IBookRepository _books;

    public CommentService(ICommentRepository comments, IBookRepository books)
    {
        _comments = comments;
        _books = books;
    }

    public async Task<List<CommentDto>> GetByBookAsync(int bookId)
    {
        var list = await _comments.GetByBookAsync(bookId);
        return list.Select(c => new CommentDto
        {
            Id = c.Id,
            BookId = c.BookId,
            UserId = c.UserId,
            Text = c.Text,
            CreatedAt = c.CreatedAt
        }).ToList();
    }

    public async Task<CommentDto> CreateAsync(int userId, CommentCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Text) || dto.Text.Length > 500)
            throw new ArgumentException("Комментарий должен быть от 1 до 500 символов");

        var book = await _books.GetByIdAsync(dto.BookId) ?? throw new KeyNotFoundException("Книга не найдена");

        var entity = new Comment
        {
            UserId = userId,
            BookId = dto.BookId,
            Text = dto.Text
        };
        entity = await _comments.AddAsync(entity);

        return new CommentDto
        {
            Id = entity.Id,
            BookId = entity.BookId,
            UserId = entity.UserId,
            Text = entity.Text,
            CreatedAt = entity.CreatedAt
        };
    }
}
