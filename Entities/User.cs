using Library.Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Library.Api.Entities;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = default!;

    [Required, MaxLength(256)]
    public string Email { get; set; } = default!;

    [Required]
    public string PasswordHash { get; set; } = default!;

    public int RoleId { get; set; }
    public Role Role { get; set; } = default!;

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

