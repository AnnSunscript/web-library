namespace Library.Api.DTO.Auth;
public class AuthResponse
{
    public string Token { get; set; } = default!;
    public string Role { get; set; } = default!;
}