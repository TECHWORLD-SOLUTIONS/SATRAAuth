using SATRAAuth.Models;

namespace SATRAAuth.Services.User
{
    public class UserDtos
    {
        public class UserResultDto
        {
            public Guid Id { get; set; }
            public string Email { get; set; } = default!;
            public string Role { get; set; } = Roles.User;
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }

 
    }
}
