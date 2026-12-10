using System.ComponentModel.DataAnnotations;

namespace SATRAAuth.Models;

public class User
{
    //public int Id { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string Role { get; set; } = Roles.User;
    public bool IsEmailVerified { get; set; }
    public bool IsFirstLogin { get; set; } = true;
    public int TokenVersion { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
