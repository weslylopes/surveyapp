using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Security;
using Microsoft.IdentityModel.Tokens;
using Moderno.Backend.Application.DTOs;
using Xunit;

namespace Backend.Tests.Unit;

/// <summary>
/// Testes unitários para JwtTokenFactory.
/// Cobre: CT-AUTH-01, CT-AUTH-02
/// </summary>
public class JwtTokenFactoryTests
{
    private const string Key = "SuperSecretKeyForTestingPurposesOnly!1234";
    private const string Issuer = "TestIssuer";
    private const string Audience = "TestAudience";

    private static ClaimsPrincipal ParseToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var validationParams = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Issuer,
            ValidAudience = Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
            ClockSkew = TimeSpan.Zero
        };
        return handler.ValidateToken(token, validationParams, out _);
    }

    /// <summary>CT-AUTH-01: Token gerado para FILIAL contém idFilial e role corretos.</summary>
    [Fact]
    public void CreateToken_FilialLogin_ContainsFilialClaimsAndRole()
    {
        var loginResult = new LoginResultDto(
            IdLogin: 42,
            TipoAcesso: "FILIAL",
            IdFilial: 5,
            IdCliente: 10);

        var token = JwtTokenFactory.CreateToken(loginResult, Key, Issuer, Audience, expiresMinutes: 60);

        Assert.False(string.IsNullOrEmpty(token));
        var principal = ParseToken(token);

        Assert.Equal("FILIAL", principal.FindFirstValue(ClaimTypes.Role));
        Assert.Equal("5", principal.FindFirstValue("idFilial"));
        Assert.Equal("10", principal.FindFirstValue("idCliente"));
    }

    /// <summary>CT-AUTH-01: Token gerado para MATRIZ NÃO contém claim idFilial.</summary>
    [Fact]
    public void CreateToken_MatrizLogin_DoesNotContainIdFilialClaim()
    {
        var loginResult = new LoginResultDto(
            IdLogin: 1,
            TipoAcesso: "MATRIZ",
            IdFilial: null,
            IdCliente: 10);

        var token = JwtTokenFactory.CreateToken(loginResult, Key, Issuer, Audience, expiresMinutes: 60);

        var principal = ParseToken(token);

        Assert.Equal("MATRIZ", principal.FindFirstValue(ClaimTypes.Role));
        Assert.Null(principal.FindFirstValue("idFilial")); // MATRIZ não tem filial
        Assert.Equal("10", principal.FindFirstValue("idCliente"));
    }

    /// <summary>CT-AUTH-02: Token expirado não é aceito na validação.</summary>
    [Fact]
    public void CreateToken_ExpiredToken_FailsValidation()
    {
        var loginResult = new LoginResultDto(
            IdLogin: 99,
            TipoAcesso: "FILIAL",
            IdFilial: 1,
            IdCliente: 1);

        // Token com -1 minuto (já expirado)
        var handler = new JwtSecurityTokenHandler();
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var jwtToken = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: [new Claim(ClaimTypes.Role, "FILIAL")],
            notBefore: DateTime.UtcNow.AddMinutes(-10),
            expires: DateTime.UtcNow.AddMinutes(-1), // expirado
            signingCredentials: creds);

        var expiredToken = handler.WriteToken(jwtToken);

        Assert.Throws<SecurityTokenExpiredException>(() => ParseToken(expiredToken));
    }

    /// <summary>TenantContext: IsEmpresaScope = true para MATRIZ e DEVELOPER.</summary>
    [Theory]
    [InlineData("MATRIZ", true)]
    [InlineData("DEVELOPER", true)]
    [InlineData("FILIAL", false)]
    [InlineData("AVALIACAO", false)]
    public void TenantContext_IsEmpresaScope_CorrectForAllProfiles(string tipoAcesso, bool expectedEmpresaScope)
    {
        var tenant = new Backend.Tests.Helpers.FakeTenantContext(tipoAcesso, idCliente: 1, idFilial: 1);
        Assert.Equal(expectedEmpresaScope, tenant.IsEmpresaScope);
    }

    /// <summary>TenantContext: IsAdmin = true apenas para DEVELOPER.</summary>
    [Theory]
    [InlineData("DEVELOPER", true)]
    [InlineData("MATRIZ", false)]
    [InlineData("FILIAL", false)]
    public void TenantContext_IsAdmin_OnlyForDeveloper(string tipoAcesso, bool expectedAdmin)
    {
        var tenant = new Backend.Tests.Helpers.FakeTenantContext(tipoAcesso, idCliente: 1, idFilial: null);
        Assert.Equal(expectedAdmin, tenant.IsAdmin);
    }
}
