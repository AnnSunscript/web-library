using Library.Api.DTO.AccessRequests;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

public class AccessRequestService : IAccessRequestService
{
    private readonly IAccessRequestRepository _requests;
    private readonly IBookRepository _books;

    public AccessRequestService(IAccessRequestRepository requests, IBookRepository books)
    {
        _requests = requests;
        _books = books;
    }

    public async Task<AccessRequestDto> CreateAsync(int userId, AccessRequestCreateDto dto)
    {
        var book = await _books.GetByIdAsync(dto.BookId) ?? throw new KeyNotFoundException("Книга не найдена");

        var entity = new AccessRequest
        {
            UserId = userId,
            BookId = dto.BookId,
            Status = "pending"
        };
        entity = await _requests.AddAsync(entity);

        return new AccessRequestDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            BookId = entity.BookId,
            Status = entity.Status,
            RequestedAt = entity.RequestedAt,
            FilePath = null
        };
    }

    public async Task<List<AccessRequestDto>> GetByUserAsync(int userId)
    {
        var list = await _requests.GetByUserAsync(userId);
        return list.Select(ar => new AccessRequestDto
        {
            Id = ar.Id,
            UserId = ar.UserId,
            BookId = ar.BookId,
            Status = ar.Status,
            RequestedAt = ar.RequestedAt,
            GrantedAt = ar.GrantedAt,
            FilePath = ar.Status == "approved" ? ar.Book.FilePath : null
        }).ToList();
    }

    public async Task<List<AccessRequestDto>> GetPendingAsync()
    {
        var list = await _requests.GetPendingAsync();
        return list.Select(ar => new AccessRequestDto
        {
            Id = ar.Id,
            UserId = ar.UserId,
            BookId = ar.BookId,
            Status = ar.Status,
            RequestedAt = ar.RequestedAt,
            GrantedAt = ar.GrantedAt
        }).ToList();
    }

    public async Task UpdateStatusAsync(int id, AccessRequestUpdateDto dto)
    {
        var request = await _requests.GetByIdAsync(id) ?? throw new KeyNotFoundException();
        if (dto.Status != "approved" && dto.Status != "rejected")
            throw new ArgumentException("Статус должен быть approved или rejected");

        request.Status = dto.Status;
        if (dto.Status == "approved")
            request.GrantedAt = DateTime.UtcNow;

        await _requests.UpdateAsync(request);
    }

    // Новый метод
    public async Task<bool> HasApprovedAccessAsync(int userId, int bookId)
    {
        var requests = await _requests.GetByUserAsync(userId);
        return requests.Any(r => r.BookId == bookId && r.Status == "approved");
    }
}
