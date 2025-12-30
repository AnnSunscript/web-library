using Library.Api.DTO.Comments;

namespace Library.Api.Services.Interfaces;

public interface ICommentService
{
    Task<List<CommentDto>> GetByBookAsync(int bookId);
    Task<CommentDto> CreateAsync(int userId, CommentCreateDto dto);
}

