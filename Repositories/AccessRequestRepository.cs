using Library.Api.Data;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class AccessRequestRepository : IAccessRequestRepository
{
    private readonly LibraryDbContext _db;
    public AccessRequestRepository(LibraryDbContext db) => _db = db;

    public Task<AccessRequest?> GetByIdAsync(int id) =>
        _db.AccessRequests.Include(ar => ar.User).Include(ar => ar.Book).FirstOrDefaultAsync(ar => ar.Id == id);

    public Task<List<AccessRequest>> GetByUserAsync(int userId) =>
        _db.AccessRequests.Include(ar => ar.Book).Where(ar => ar.UserId == userId).ToListAsync();

    public Task<List<AccessRequest>> GetPendingAsync() =>
        _db.AccessRequests.Include(ar => ar.User).Include(ar => ar.Book).Where(ar => ar.Status == "pending").ToListAsync();

    public async Task<AccessRequest> AddAsync(AccessRequest request)
    {
        _db.AccessRequests.Add(request);
        await _db.SaveChangesAsync();
        return request;
    }

    public async Task UpdateAsync(AccessRequest request)
    {
        _db.AccessRequests.Update(request);
        await _db.SaveChangesAsync();
    }
}
