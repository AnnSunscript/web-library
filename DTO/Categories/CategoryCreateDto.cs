namespace Library.Api.DTO.Categories;
public class CategoryCreateDto
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}