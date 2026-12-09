namespace SATRAAuth.Models
{
    public class SeedUser
    {
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Role { get; set; } = Roles.User;
    }
}
