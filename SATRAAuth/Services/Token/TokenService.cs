using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SATRAAuth.Models;
using SATRAAuth.Services.Token;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SATRAAuth.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwt;
    private readonly IConfiguration _configuration;
    public TokenService(JwtSettings jwt, IConfiguration configuration)
    {
        _jwt = jwt;
        _configuration = configuration;
    }

    public string CreateToken(Models.User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("ver", user.TokenVersion.ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpirationMinutes);
        var jwt = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    //public string CreateRefreshToken(Models.User user)
    //{
    //    var claims = new[]
    //    {
    //        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    //        new Claim("ver", user.TokenVersion.ToString())
    //    };
    //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
    //    var expires = DateTime.UtcNow.AddDays(7); 
    //    var jwt = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims,
    //        expires: expires,
    //        signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
    //    return new JwtSecurityTokenHandler().WriteToken(jwt);
    //}
    public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]));

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
        if (securityToken is JwtSecurityToken jwtToken && jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256))
            return principal;
        return null;
    }

}

