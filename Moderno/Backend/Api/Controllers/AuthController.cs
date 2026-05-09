using Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthApplicationService authService, IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> LoginAsync([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var loginResult = await authService.LoginAsync(request, cancellationToken);
            if (loginResult is null)
            {
                return Unauthorized("Login ou senha incorretos!");
            }

            var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key not configured.");
            var issuer = configuration["Jwt:Issuer"] ?? "ProjetoMigracao.Api";
            var audience = configuration["Jwt:Audience"] ?? "ProjetoMigracao.Client";
            var expiresMinutes = int.TryParse(configuration["Jwt:ExpiresMinutes"], out var parsed) ? parsed : 180;

            var token = JwtTokenFactory.CreateToken(loginResult, key, issuer, audience, expiresMinutes);

            return Ok(new LoginResponseDto(
                token,
                "Bearer",
                expiresMinutes * 60,
                loginResult.IdLogin,
                loginResult.TipoAcesso,
                loginResult.IdFilial,
                loginResult.IdCliente));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    public sealed record LoginResponseDto(
        string AccessToken,
        string TokenType,
        int ExpiresIn,
        int? IdLogin,
        string? TipoAcesso,
        int? IdFilial,
        int? IdCliente);
}
