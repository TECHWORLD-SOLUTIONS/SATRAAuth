using System.ComponentModel.DataAnnotations;

namespace SATRAAuth.Services.Auth
{
    public class AuthDtos
    {
        public class AuthResultDto
        {
            public string Email { get; set; } = default!;
            public string Message { get; set; } = default!;
            public bool RequireOtp { get; set; }
            public string? Token { get; set; }
            public DateTime? ExpiresAt { get; set; }
        }

        public class AuthLoginDto
        {
            [Required(ErrorMessage = "Vui lòng nhập email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            public string Email { get; set; } = default!;
            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            public string Password { get; set; } = default!;
        }

        public class AuthRegisterDto
        {
            [Required(ErrorMessage = "Vui lòng nhập email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            public string Email { get; set; } = default!;
            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            [StringLength(16, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 đến 16 ký tự")]
            public string Password { get; set; } = default!;
        }

        public class AuthOtpDto
        {
            [Required(ErrorMessage = "Vui lòng nhập email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            public string Email { get; set; }
            [Required(ErrorMessage = "Vui lòng nhập mã Otp")]
            public string Otp { get; set; }
        }

    }
}
