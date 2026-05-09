using Moderno.Backend.Domain.Interfaces;

namespace Moderno.Backend.Infrastructure.Services;

/// <summary>
/// Implementação nula do ITenantContext usada durante migrations e testes de integração.
/// Desativa todos os Global Query Filters (comportamento equivalente ao perfil DEVELOPER).
/// NUNCA registrar este tipo no DI de produção.
/// </summary>
public sealed class NullTenantContext : ITenantContext
{
    public string? TipoAcesso => "DEVELOPER";
    public int? IdCliente => null;
    public int? IdFilial => null;
    public bool IsAdmin => true;
    public bool IsEmpresaScope => true;
}
