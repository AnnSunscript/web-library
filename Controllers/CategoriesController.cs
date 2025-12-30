using Library.Api.DTO.Categories;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categories;
    public CategoriesController(ICategoryService categories) => _categories = categories;

    [HttpGet]
    [Authorize(Policy = "ReaderOrHigher")]
    public async Task<IActionResult> GetAll() => Ok(await _categories.GetAllAsync());

    [HttpPost]
    [Authorize(Policy = "LibrarianOrAdmin")]
    public async Task<IActionResult> Create([FromBody] CategoryCreateDto dto)
        => Ok(await _categories.CreateAsync(dto));
}

