using Library.Api.Data;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly LibraryDbContext _db;
    public CategoryRepository(LibraryDbContext db) => _db = db;

    public Task<List<Category>> GetAllAsync() =>
        _db.Categories.OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        _db.Categories.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Category> AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }
}
