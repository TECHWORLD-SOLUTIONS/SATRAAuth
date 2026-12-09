using SATRAAuth.Enums;
using System.Security.Cryptography;

namespace SATRAAuth.Services.Otp
{
    public interface IOtpService
    {
        Task SendAsync(string to, OtpType purpose);
        Task<bool> VerifyAsync(string to, OtpType purpose, string code);
    }
}

