using System.Security.Claims;

namespace SATRAAuth.Services.Token
{
    public interface ITokenService
    {
        string CreateToken(Models.User user);
        //string CreateRefreshToken(Models.User user);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}

