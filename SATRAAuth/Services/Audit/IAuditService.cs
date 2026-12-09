using SATRAAuth.Base;

namespace SATRAAuth.Services.Audit
{
    public interface IAuditService
    {
        Task LogAsync(Guid? userId, string email, string action, string? detail = null);
        Task<PagedResult<AuditDtos.AuditLogResultDto>> GetAllAsync(string? Username, int? pageIndex, int? pageSize);
    }
}
