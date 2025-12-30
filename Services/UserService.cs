using Library.Api.DTO.Users;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace Library.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users) => _users = users;

    public async Task<List<UserDto>> GetAllAsync()
    {
        var list = await _users.GetAllAsync();
        return list.Select(u => new UserDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Role = u.Role.Name,
            RegisteredAt = u.RegisteredAt
        }).ToList();
    }

    public async Task<UserDto> CreateAsync(UserCreateDto dto)
    {
        var role = await _users.GetRoleByNameAsync(dto.Role) ?? await _users.GetRoleByNameAsync("reader")!;
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = HashPassword(dto.Password),
            RoleId = role!.Id
        };
        user = await _users.AddAsync(user);

        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = role!.Name,
            RegisteredAt = user.RegisteredAt
        };
    }

    public async Task UpdateAsync(int id, UserUpdateDto dto)
    {
        var user = await _users.GetByIdAsync(id) ?? throw new KeyNotFoundException();
        if (!string.IsNullOrWhiteSpace(dto.Name))
            user.Name = dto.Name!;
        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            var role = await _users.GetRoleByNameAsync(dto.Role!);
            if (role is null) throw new ArgumentException("Unknown role");
            user.RoleId = role.Id;
        }
        await _users.UpdateAsync(user);
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _users.GetByIdAsync(id) ?? throw new KeyNotFoundException();
        await _users.DeleteAsync(user);
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] subkey = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 100_000, 32);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(subkey)}";
    }
}
