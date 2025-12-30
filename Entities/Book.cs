using Library.Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Library.Api.Entities;

public class Book
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = default!;

    [Required, MaxLength(150)]
    public string Author { get; set; } = default!;

    [Range(1800, 9999)]
    public int Year { get; set; }

    [MaxLength(50)]
    public string? Type { get; set; }

    [MaxLength(50)]
    public string? Format { get; set; }

    [MaxLength(300)]
    public string? Keywords { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public string? FilePath { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
