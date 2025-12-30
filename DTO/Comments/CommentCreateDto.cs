namespace Library.Api.DTO.Comments;
public class CommentCreateDto
{
    public int BookId { get; set; }
    public string Text { get; set; } = default!;
}