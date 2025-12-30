namespace Library.Api.DTO.Users;
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
    public DateTime RegisteredAt { get; set; }
}