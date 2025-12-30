using Library.Api.DTO.Categories;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;

    public CategoryService(ICategoryRepository categories) => _categories = categories;

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var list = await _categories.GetAllAsync();
        return list.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        }).ToList();
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateDto dto)
    {
        var entity = new Category { Name = dto.Name, Description = dto.Description };
        entity = await _categories.AddAsync(entity);
        return new CategoryDto { Id = entity.Id, Name = entity.Name, Description = entity.Description };
    }
}
