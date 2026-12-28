using System.Security.Cryptography;
using System.Text;
using SATRAAuth.Models;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Services.Email;
using SATRAAuth.Enums;

namespace SATRAAuth.Services.Otp
{
    public class OtpService : IOtpService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly IEmailService _email;
        public OtpService(IConfiguration config, AppDbContext db, IEmailService email)
        {
            _config = config;
            _db = db;
            _email = email;
        }

        public async Task SendAsync(string to, OtpType purpose)
        {
            var ExpireMinutes = 5;
            var olds = await _db.Otps.Where(o => o.Email == to && o.Purpose == purpose && !o.IsUsed).ToListAsync();
            olds.ForEach(o => o.IsUsed = true);

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            _db.Otps.Add(new Models.Otp
            {
                Email = to,
                Purpose = purpose,
                CodeHash = Hash(to, code),
                ExpiredAt = DateTime.UtcNow.AddMinutes(ExpireMinutes)
            });
            await _db.SaveChangesAsync();

            await _email.SendAsync(
                to,
                "Mã xác thực OTP", $"Mã OTP của bạn là: {code}\nMã có hiệu lực trong {ExpireMinutes} phút. Không chia sẻ mã này cho ai.", BuildOtpHtml(code, ExpireMinutes));
        }

        public async Task<bool> VerifyAsync(string to, OtpType purpose, string code)
        {
            var otp = await _db.Otps
                .Where(o => o.Email == to && o.Purpose == purpose && !o.IsUsed && o.ExpiredAt > DateTime.UtcNow)
                .OrderByDescending(o => o.Id)
                .FirstOrDefaultAsync();
            if (otp == null) return false;

            otp.Attempts++;
            if (otp.Attempts > 5) { otp.IsUsed = true; await _db.SaveChangesAsync(); return false; }

            var ok = Hash(to, code) == otp.CodeHash;
            if (ok) otp.IsUsed = true;
            await _db.SaveChangesAsync();
            return ok;
        }

        private static string Hash(string email, string code)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{email}:{code}")));
        }

        private static string BuildOtpHtml(string code, int minutes)
        {
            return $"""
             <div style="background:#f4f6f8;padding:24px 12px;font-family:Arial,Helvetica,sans-serif;">
               <table role="presentation" align="center" width="100%" style="max-width:480px;background:#ffffff;border-radius:12px;padding:32px;">
                 <tr><td style="text-align:center;">
                   <h2 style="margin:0 0 8px;color:#1a1a1a;">Mã xác thực OTP</h2>
                   <p style="margin:0 0 24px;color:#555555;font-size:14px;">Dùng mã bên dưới để hoàn tất xác thực tài khoản của bạn.</p>
                   <div style="display:inline-block;background:#eef3ff;color:#1d4ed8;font-size:32px;font-weight:bold;letter-spacing:8px;padding:14px 24px;border-radius:8px;">{code}</div>
                   <p style="margin:24px 0 0;color:#555555;font-size:13px;">Mã có hiệu lực trong <b>{minutes} phút</b>.</p>
                   <p style="margin:8px 0 0;color:#999999;font-size:12px;">Không chia sẻ mã này cho bất kỳ ai. Nếu bạn không yêu cầu mã OTP, hãy bỏ qua email này.</p>
                 </td></tr>
               </table>
             </div>
             """;
        }
    }
}
