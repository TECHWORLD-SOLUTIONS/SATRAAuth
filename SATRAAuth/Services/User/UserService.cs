using MailKit.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Base;
using SATRAAuth.Enums;
using SATRAAuth.Models;
using SATRAAuth.Services.Audit;
using SATRAAuth.Services.Email;
using System.Security.Claims;
using System.Security.Cryptography;

namespace SATRAAuth.Services.User
{
    public class UserService : IUserService
    {
        public readonly AppDbContext _db;
        public readonly IEmailService _email;
        public readonly IAuditService _audit;
        private readonly IHttpContextAccessor _http;

        public UserService(AppDbContext db, IEmailService email, IAuditService audit, IHttpContextAccessor http)
        {
            _db = db;
            _email = email;
            _audit = audit;
            _http = http;
        }

        public async Task<PagedResult<UserDtos.UserResultDto>> GetAllAsync(string? Username, /*string? Role,*/ int? pageIndex, int? pageSize, Guid adminId, string adminEmail)
        {
            var query = _db.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(Username))
            {
                var keyword = Username.Trim().ToLower();
                query = query.Where(u => u.Email.Contains(keyword));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(u => u.Id)
                .Skip((pageIndex.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .Select(u => new UserDtos.UserResultDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
            var detail = string.IsNullOrWhiteSpace(Username)
            ? "Xem danh sách User"
            : $"Xem danh sách User, Tìm kiếm: {Username.Trim()}";
            await _audit.LogAsync(adminId, adminEmail, "ViewUsers", detail);
            return new PagedResult<UserDtos.UserResultDto>
            {
                TotalCount = totalCount,
                PageIndex = pageIndex.Value,
                PageSize = pageSize.Value,
                Items = items
            };
        }

        //public async Task<string> ResetPassword(Guid id, Guid adminId, string adminEmail)
        //{
        //    var user = await _db.Users.FindAsync(id);
        //    if (user == null) 
        //        throw new ArgumentException("Không tìm thấy user");

        //    var newPassword = GeneratePassword(12);
        //    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        //    user.IsFirstLogin = true; 
        //    user.TokenVersion++;     
        //    await _db.SaveChangesAsync();

        //    await _email.SendAsync(user.Email, "Mật khẩu của bạn đã được đặt lại",
        //        $"Quản trị viên đã đặt lại mật khẩu của bạn.\nMật khẩu mới: {newPassword}\nBạn cần đăng nhập lại và xác thực OTP.");

        //    //var currentUser = _http.HttpContext!.User;
        //    //var adminEmail = currentUser.FindFirstValue(ClaimTypes.Email)!;
        //    //var adminId = int.Parse(currentUser.FindFirstValue(ClaimTypes.NameIdentifier)!);
        //    await _audit.LogAsync(adminId, adminEmail, "ResetPassword", $"Reset mật khẩu cho {user.Email}");

        //    return new string($"Đã reset mật khẩu và gửi về {user.Email}");
        //}
        public async Task<string> ResetPassword(Guid id, Guid adminId, string adminEmail)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                throw new ArgumentException("Không tìm thấy user");

            var newPassword = GeneratePassword(12);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.IsFirstLogin = true;
            user.TokenVersion++;

            await _db.SaveChangesAsync();

            await _email.SendAsync(
                user.Email,
                "Mật khẩu của bạn đã được đặt lại",
                $"Quản trị viên đã đặt lại mật khẩu của bạn.\nMật khẩu mới: {newPassword}\nBạn cần đăng nhập lại và xác thực OTP.",
                BuildResetPasswordHtml(newPassword));

            await _audit.LogAsync(
                adminId,
                adminEmail,
                "ResetPassword",
                $"Reset mật khẩu cho {user.Email}");

            return $"Đã reset mật khẩu và gửi về {user.Email}";
        }

        private static string BuildResetPasswordHtml(string newPassword) => $"""
        <div style="background:#f4f6f8;padding:24px 12px;font-family:Arial,Helvetica,sans-serif;">
          <table role="presentation" align="center" width="100%" style="max-width:480px;background:#ffffff;border-radius:12px;padding:32px;">
            <tr>
              <td style="text-align:center;">
                <h2 style="margin:0 0 8px;color:#1a1a1a;">Mật khẩu đã được đặt lại</h2>

                <p style="margin:0 0 24px;color:#555555;font-size:14px;">
                  Quản trị viên đã thực hiện đặt lại mật khẩu cho tài khoản của bạn.
                </p>

                <div style="display:inline-block;background:#eef3ff;color:#1d4ed8;font-size:24px;font-weight:bold;letter-spacing:2px;padding:14px 24px;border-radius:8px;">
                  {System.Net.WebUtility.HtmlEncode(newPassword)}
                </div>

                <p style="margin:24px 0 0;color:#555555;font-size:13px;">
                  Đây là mật khẩu mới của bạn. Vui lòng đăng nhập lại để tiếp tục sử dụng tài khoản.
                </p>

                <p style="margin:8px 0 0;color:#d97706;font-size:13px;font-weight:bold;">
                  Bạn cần xác thực OTP khi đăng nhập lần tiếp theo.
                </p>

                <p style="margin:24px 0 0;color:#999999;font-size:12px;">
                  Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng liên hệ quản trị viên.
                  Không chia sẻ mật khẩu này cho bất kỳ ai.
                </p>
              </td>
            </tr>
          </table>
        </div>
        """;

        private static string GeneratePassword(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$%";
            return new string(Enumerable.Range(0, length).Select(_ => chars[RandomNumberGenerator.GetInt32(chars.Length)]).ToArray());
        }

        public async Task<UserDtos.UserResultDto?> Me(Guid id)
        {
            var u = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (u == null)
                return null;

            return new UserDtos.UserResultDto
            {
                Id = u.Id,
                Email = u.Email,
                Role = u.Role,
                CreatedAt = u.CreatedAt
            };
        }
    }
}
