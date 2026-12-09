using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Base;
using SATRAAuth.Hubs;
using SATRAAuth.Models;

namespace SATRAAuth.Services.Audit
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _db;
        private readonly IHubContext<AuditHub> _hub;
        public AuditService(AppDbContext db, IHubContext<AuditHub> hub)
        {
            _db = db;
            _hub = hub;
        }
        public async Task LogAsync(Guid? userId, string email, string action, string? detail = null)
        {
            var log = new AuditLog { UserId = userId, Email = email, Action = action, Detail = detail };
            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(AuditHub.AdminGroup).SendAsync("ReceiveAudit", new
            {
                log.Id,
                log.UserId,
                log.Email,
                log.Action,
                log.Detail,
                log.CreatedAt
            });
        }

        public async Task<PagedResult<AuditDtos.AuditLogResultDto>> GetAllAsync(string? Username, int? pageIndex, int? pageSize)
        {
            var query = _db.AuditLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(Username))
            {
                var keyword = Username.Trim().ToLower();
                query = query.Where(u => u.Email.Contains(keyword));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(l => l.Id)
                .Skip((pageIndex.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .Select(u => new AuditDtos.AuditLogResultDto
                {
                    Id = u.Id,
                    UserId = u.UserId,
                    Email = u.Email,
                    Action = u.Action,
                    Detail = u.Detail,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
            return new PagedResult<AuditDtos.AuditLogResultDto>
            {
                TotalCount = totalCount,
                PageIndex = pageIndex.Value,
                PageSize = pageSize.Value,
                Items = items
            };
        }
    }
}