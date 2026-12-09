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
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class AuthRegisterDto
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class AuthOtpDto
        {
            public string Email { get; set; }
            public string Otp { get; set; }
        }

    }
}
