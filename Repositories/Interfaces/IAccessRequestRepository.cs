using Library.Api.Entities;

namespace Library.Api.Repositories.Interfaces;

public interface IAccessRequestRepository
{
    Task<AccessRequest?> GetByIdAsync(int id);
    Task<List<AccessRequest>> GetByUserAsync(int userId);
    Task<List<AccessRequest>> GetPendingAsync();
    Task<AccessRequest> AddAsync(AccessRequest request);
    Task UpdateAsync(AccessRequest request);
}
