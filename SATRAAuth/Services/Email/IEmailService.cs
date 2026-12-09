namespace SATRAAuth.Services.Email
{
    public interface IEmailService
    {
        //Task SendAsync(string to, string subject, string body);
        Task SendAsync(string to, string subject, string body, string? htmlBody = null);
    }
}

