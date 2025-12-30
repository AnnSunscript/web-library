using System.ComponentModel.DataAnnotations;

namespace Library.Api.Entities;

public class Role
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = default!; // admin, librarian, reader

    public ICollection<User> Users { get; set; } = new List<User>();
}
