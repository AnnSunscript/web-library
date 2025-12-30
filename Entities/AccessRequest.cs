using System.ComponentModel.DataAnnotations;

namespace Library.Api.Entities;

public class AccessRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = default!;
    public int BookId { get; set; }
    public Book Book { get; set; } = default!;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "pending"; // pending, approved, rejected
    public DateTime? GrantedAt { get; set; }
}

