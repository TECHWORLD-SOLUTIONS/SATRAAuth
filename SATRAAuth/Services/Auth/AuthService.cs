using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Base;
using SATRAAuth.Enums;
using SATRAAuth.Models;
using SATRAAuth.Services.Audit;
using SATRAAuth.Services.Auth;
using SATRAAuth.Services.Otp;
using SATRAAuth.Services.Token;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using static SATRAAuth.Services.Auth.AuthDtos;
using static System.Net.WebRequestMethods;

namespace SATRAAuth.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IOtpService _otp;
        private readonly IAuditService _audit;
        private readonly ITokenService _token;
        private readonly JwtSettings _jwt;
        public AuthService(AppDbContext AppDb, IOtpService otp, IAuditService audit, ITokenService token, JwtSettings jwt)
        {
            _db = AppDb;
            _otp = otp;
            _audit = audit;
            _token = token;
            _jwt = jwt;
        }
        public async Task<AuthResultDto> RegisterRequest(AuthRegisterDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is { IsEmailVerified: true })
                throw new ArgumentException("Email này đã tồn tại. Vui lòng sử dụng Email khác");

            if (user == null)
            {
                user = new Models.User { Email = email, Role = Roles.User };
                _db.Users.Add(user);
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            await _db.SaveChangesAsync();

            await _otp.SendAsync(email, OtpType.Register);
            await _audit.LogAsync(user.Id, email, "Register", "Đăng ký, chờ xác thực OTP");
            return new AuthDtos.AuthResultDto
            {
                Email = email,
                Message = "OTP đã được gửi tới Email, vui lòng xác thực để kích hoạt tài khoản",
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                RequireOtp = true,
                Token = null,
            };
        }
        public async Task<AuthResultDto> VerifyOtpRequest(AuthOtpDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            if (!await _otp.VerifyAsync(email, OtpType.Register, dto.Otp))
                throw new ArgumentException("OTP không đúng hoặc đã hết hạn");

            var user = await _db.Users.FirstAsync(u => u.Email == email);
            user.IsEmailVerified = true;
            await _db.SaveChangesAsync();

            await _audit.LogAsync(user.Id, email, "VerifyRegister", "Kích hoạt tài khoản");
            //return Ok(new { message = "Kích hoạt thành công, hãy đăng nhập" });
            return new AuthDtos.AuthResultDto
            {
                Email = email,
                Message = "Kích hoạt thành công, hãy đăng nhập",
                ExpiresAt = null,
                RequireOtp = false,
                Token = null,
            };
        }
        public async Task<AuthResultDto> LoginRequest(AuthLoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                await _audit.LogAsync(user?.Id, email, "LoginFailed", "First login completed via OTP");
                throw new ArgumentException("Sai password hoặc Email");
            }

            if (!user.IsEmailVerified)
                throw new ArgumentException("Tài khoản chưa xác thực email");

            if (user.IsFirstLogin)
            {
                await _otp.SendAsync(email, OtpType.Login);
                await _audit.LogAsync(user.Id, email, "LoginOtpSent", "Đăng nhập lần đầu, yêu cầu mã OTP");
                return new AuthDtos.AuthResultDto
                {
                    Email = email,
                    Message = "OTP đã được gửi tới Email, vui lòng xác thực để đăng nhập",
                    ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                    RequireOtp = true,
                    Token = null,
                };
            }

            var token = _token.CreateToken(user);
            var exp = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes);
            await _audit.LogAsync(user.Id, email, "Login", "Login thành công");
            return new AuthDtos.AuthResultDto
            {
                Email = email,
                Message = "Login completed",
                ExpiresAt = exp,
                RequireOtp = false,
                Token = token,
            };
        }

        public async Task<AuthResultDto> LoginResponse(AuthOtpDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            if (!await _otp.VerifyAsync(email, OtpType.Login, dto.Otp))
                //return BadRequest(new { message = "OTP không đúng hoặc đã hết hạn" });
                throw new ArgumentException("Sai mã OTP hoặc hết hạn");

            var user = await _db.Users.FirstAsync(u => u.Email == email);
            user.IsFirstLogin = false;
            await _db.SaveChangesAsync();

            var token = _token.CreateToken(user);
            var exp = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes);
            await _audit.LogAsync(user.Id, email, "Login", "Đăng nhập lần đầu, yêu cầu mã OTP");
            return new AuthDtos.AuthResultDto
            {
                Email = email,
                Message = "Xác thực thành công",
                ExpiresAt = exp,
                RequireOtp = false,
                Token = token,
            };
        }
        public async Task<AuthResultDto> RefreshTokenRequest(string token)
        {
            var principal = _token.GetPrincipalFromExpiredToken(token);
            if (principal == null)
                throw new ArgumentException("Token không hợp lệ");

            if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || !int.TryParse(principal.FindFirstValue("ver"), out var ver))
                throw new ArgumentException("Token không hợp lệ");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || !user.IsEmailVerified || user.TokenVersion != ver)
                throw new ArgumentException("Token đã bị thu hồi, vui lòng đăng nhập lại");

            var newToken = _token.CreateToken(user);
            var exp = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes);
            await _audit.LogAsync(user.Id, user.Email, "RefreshToken", "Làm mới token");
            return new AuthResultDto 
            { 
                Email = user.Email, 
                Message = "OK", 
                ExpiresAt = exp, 
                RequireOtp = false, 
                Token = newToken 
            };
        }
    }
}
