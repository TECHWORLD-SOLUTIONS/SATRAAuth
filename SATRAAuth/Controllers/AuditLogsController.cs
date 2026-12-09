using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Base;
using SATRAAuth.Models;
using SATRAAuth.Services.Audit;

namespace SATRAAuth.Controllers
{
    [ApiController]
    [Route("api/audit-logs")]
    [Authorize(Roles = Roles.Admin)]

    public class AuditLogsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IAuditService _audit;
        public AuditLogsController(AppDbContext db, IAuditService audit)
        {
            _db = db;
            _audit = audit;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(string? Username, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 20)
        {
            var pagedResult = await _audit.GetAllAsync(Username, pageIndex, pageSize);
            if (!pagedResult.Items.Any())
                return Ok(ApiResponse<PagedResult<AuditDtos.AuditLogResultDto>>.ReturnResult("No result", pagedResult, 200));

            return Ok(ApiResponse<PagedResult<AuditDtos.AuditLogResultDto>>.ReturnResult("Get list Audit success", pagedResult, 200));
        }
    }
}
