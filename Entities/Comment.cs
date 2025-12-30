using System.ComponentModel.DataAnnotations;

namespace Library.Api.Entities;

public class Comment
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public int BookId { get; set; }
    public Book Book { get; set; } = default!;

    [Required, MaxLength(500)]
    public string Text { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
