namespace Library.Api.DTO.Books;
public class BookCreateDto
{
    public string Title { get; set; } = default!;
    public string Author { get; set; } = default!;
    public int Year { get; set; }
    public string? Type { get; set; }
    public string? Format { get; set; }
    public string? Keywords { get; set; }
    public int? CategoryId { get; set; }
    public string? FilePath { get; set; }
}