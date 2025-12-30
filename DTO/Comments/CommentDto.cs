namespace Library.Api.DTO.Comments;
public class CommentDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}