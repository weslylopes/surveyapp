using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Moderno.Backend.Domain.Interfaces;

namespace Moderno.Backend.Infrastructure.Services;

/// <summary>
/// Implementação do contexto de tenant baseada nas Claims do JWT.
/// Registrada como Scoped para garantir um contexto por request HTTP.
/// </summary>
public sealed class TenantContext : ITenantContext
{
    private const string ClaimIdFilial = "idFilial";
    private const string ClaimIdCliente = "idCliente";

    public string? TipoAcesso { get; }
    public int? IdCliente { get; }
    public int? IdFilial { get; }
    public bool IsAdmin => TipoAcesso == "DEVELOPER";
    public bool IsEmpresaScope => TipoAcesso is "MATRIZ" or "DEVELOPER";

    public TenantContext(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user is null) return;

        TipoAcesso = user.FindFirstValue(ClaimTypes.Role);

        if (int.TryParse(user.FindFirstValue(ClaimIdCliente), out var clienteId))
            IdCliente = clienteId;

        if (int.TryParse(user.FindFirstValue(ClaimIdFilial), out var filialId))
            IdFilial = filialId;
    }
}
