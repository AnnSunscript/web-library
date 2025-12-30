using Library.Api.DTO.Users;

namespace Library.Api.Services.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto> CreateAsync(UserCreateDto dto);
    Task UpdateAsync(int id, UserUpdateDto dto);
    Task DeleteAsync(int id);
}
