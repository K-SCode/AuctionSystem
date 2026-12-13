using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuctionSystem.Api.Domain;
using Microsoft.IdentityModel.Tokens;

namespace AuctionSystem.Api.Features.Auth;

public class TokenProvider(IConfiguration configuration) : ITokenProvider
{
    public string Create(User user)
    {
        var key = Encoding.UTF8.GetBytes(configuration.GetSection("Jwt:Key").Value!);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Expires = DateTime.UtcNow.AddDays(configuration.GetValue<int>("Jwt:Expires")),
            IssuedAt = DateTime.UtcNow,
            Issuer = configuration.GetSection("Jwt:Issuer").Value,
            Audience = configuration.GetSection("Jwt:Audience").Value,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                ])
        };
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}