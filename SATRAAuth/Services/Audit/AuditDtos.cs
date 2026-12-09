namespace SATRAAuth.Services.Audit
{
    public class AuditDtos
    {
        public class AuditLogResultDto
        {
            public Guid Id { get; set; }
            public Guid? UserId { get; set; }
            public string Email { get; set; } = default!;
            public string Action { get; set; } = default!;
            public string? Detail { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }
    }
}
