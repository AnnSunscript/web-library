using Library.Api.DTO.AccessRequests;

namespace Library.Api.Services.Interfaces;

public interface IAccessRequestService
{
    Task<AccessRequestDto> CreateAsync(int userId, AccessRequestCreateDto dto);
    Task<List<AccessRequestDto>> GetByUserAsync(int userId);
    Task<List<AccessRequestDto>> GetPendingAsync();
    Task UpdateStatusAsync(int id, AccessRequestUpdateDto dto);
    Task<bool> HasApprovedAccessAsync(int userId, int bookId);
}
