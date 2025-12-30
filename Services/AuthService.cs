using Library.Api.DTO.Auth;
using Library.Api.Entities;
using Library.Api.Repositories.Interfaces;
using Library.Api.Security;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace Library.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly JwtTokenGenerator _jwt;

    public AuthService(IUserRepository users, JwtTokenGenerator jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByEmailAsync(request.Email);
        if (user is null) return null;

        if (!VerifyPassword(request.Password, user.PasswordHash)) return null;

        var token = _jwt.GenerateToken(user);
        return new AuthResponse { Token = token, Role = user.Role.Name };
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var existing = await _users.GetByEmailAsync(request.Email);
        if (existing is not null) return null;

        var role = await _users.GetRoleByNameAsync(request.Role) ?? await _users.GetRoleByNameAsync("reader")!;
        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            RoleId = role!.Id
        };
        await _users.AddAsync(user);

        var token = _jwt.GenerateToken(user);
        return new AuthResponse { Token = token, Role = role!.Name };
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] subkey = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 100_000, 32);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(subkey)}";
    }

    private static bool VerifyPassword(string password, string hash)
    {
        var parts = hash.Split(':');
        if (parts.Length != 2) return false;
        var salt = Convert.FromBase64String(parts[0]);
        var expected = parts[1];
        var subkey = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 100_000, 32);
        return Convert.ToBase64String(subkey) == expected;
    }
}
