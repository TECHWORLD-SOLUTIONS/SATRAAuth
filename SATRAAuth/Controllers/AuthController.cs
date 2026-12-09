using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SATRAAuth.Base;
using SATRAAuth.Services.Auth;
using static SATRAAuth.Services.Auth.AuthDtos;

namespace SATRAAuth.Controllers
{
    [ApiController]
    [Route("api/auth")]
    //[SwaggerGroupOrder(1)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(AuthDtos.AuthRegisterDto dto)
        {
            var result = await _authService.RegisterRequest(dto);
            return Ok(ApiResponse<AuthDtos.AuthResultDto>.ReturnResult("Register success", result, 200));
        }

        [HttpPost("verify-register")]
        public async Task<IActionResult> VerifyRegister(AuthDtos.AuthOtpDto dto)
        {
            var result = await _authService.VerifyOtpRequest(dto);
            return Ok(ApiResponse<AuthDtos.AuthResultDto>.ReturnResult("Verify Register OTP success", result, 200));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthDtos.AuthLoginDto dto)
        {
            var result = await _authService.LoginRequest(dto);
            return Ok(ApiResponse<AuthDtos.AuthResultDto>.ReturnResult("Login success", result, 200));
        }

        [HttpPost("verify-login-otp")]
        public async Task<IActionResult> VerifyLoginOtp(AuthOtpDto dto)
        {
            var result = await _authService.LoginResponse(dto);
            return Ok(ApiResponse<AuthResultDto>.ReturnResult("Verify login OTP success", result, 200));
        }

        //[HttpPost("refresh-token")]
        //public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        //{
        //    var result = await _authService.RefreshTokenRequest(refreshToken);
        //    return Ok(ApiResponse<AuthResultDto>.ReturnResult("Refresh token success", result, 200));
        //}
    }
}
