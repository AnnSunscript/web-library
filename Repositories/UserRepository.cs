using Library.Api.Data;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly LibraryDbContext _db;

    public UserRepository(LibraryDbContext db) => _db = db;

    public Task<User?> GetByIdAsync(int id) =>
        _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByEmailAsync(string email) =>
        _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);

    public Task<List<User>> GetAllAsync() =>
        _db.Users.Include(u => u.Role).OrderBy(u => u.Id).ToListAsync();

    public async Task<User> AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        _db.Users.Update(user);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(User user)
    {
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }

    public Task<Role?> GetRoleByNameAsync(string roleName) =>
        _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
}

