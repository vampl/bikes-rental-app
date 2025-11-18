using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BikesRental.API.Features.Auth.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BikesRental.API.Features.Auth.Services;

public class JwtProvider(IOptions<JwtOptions> options) : IJwtProvider
{
    public string Generate(Guid userId, string login)
    {
        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, login)
        ];

        SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(options.Value.Key));
        SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha512Signature);

        JwtSecurityToken token = new(
            issuer: options.Value.Issuer,
            audience: options.Value.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(options.Value.ExpireMinutes),
            signingCredentials: signingCredentials);
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
