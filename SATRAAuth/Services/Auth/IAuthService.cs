using SATRAAuth.Enums;
using SATRAAuth.Models;
using static SATRAAuth.Services.Auth.AuthDtos;

namespace SATRAAuth.Services.Auth;

public interface IAuthService
{
    Task<AuthResultDto> RegisterRequest(AuthRegisterDto dto);
    Task<AuthResultDto> VerifyOtpRequest(AuthOtpDto dto);
    Task<AuthResultDto> LoginRequest(AuthLoginDto dto);
    Task<AuthResultDto> LoginResponse(AuthOtpDto dto);
    Task<AuthResultDto> RefreshTokenRequest(string token);
}
