using Library.Api.DTO.Categories;

namespace Library.Api.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto> CreateAsync(CategoryCreateDto dto);
}

