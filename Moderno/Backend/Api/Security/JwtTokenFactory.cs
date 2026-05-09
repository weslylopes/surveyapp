using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Moderno.Backend.Application.DTOs;

namespace Api.Security;

public static class JwtTokenFactory
{
    public static string CreateToken(LoginResultDto loginResult, string key, string issuer, string audience, int expiresMinutes)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, loginResult.IdLogin?.ToString() ?? "0"),
            new(JwtRegisteredClaimNames.UniqueName, loginResult.IdLogin?.ToString() ?? "0"),
            new(ClaimTypes.Name, loginResult.IdLogin?.ToString() ?? "0"),
            new(ClaimTypes.Role, loginResult.TipoAcesso ?? string.Empty)
        };

        if (loginResult.IdFilial.HasValue)
        {
            claims.Add(new Claim("idFilial", loginResult.IdFilial.Value.ToString()));
        }

        if (loginResult.IdCliente.HasValue)
        {
            claims.Add(new Claim("idCliente", loginResult.IdCliente.Value.ToString()));
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
