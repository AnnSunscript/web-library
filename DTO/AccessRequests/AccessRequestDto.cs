namespace Library.Api.DTO.AccessRequests;

public class AccessRequestDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BookId { get; set; }
    public string Status { get; set; } = default!;
    public DateTime RequestedAt { get; set; }
    public string? FilePath { get; set; }
    public DateTime? GrantedAt { get; set; }
}

