using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Domain.Interfaces;
using Moderno.Backend.Domain.Persistence;

namespace Backend.Tests.Helpers;

/// <summary>
/// Cria AppDbContext in-memory com TenantContext mockado para testes unitários.
/// Cada chamada retorna um banco isolado (nome único via Guid).
/// </summary>
public static class InMemoryDbHelper
{
    public static AppDbContext CriarContexto(ITenantContext tenant, string? nomeBanco = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nomeBanco ?? Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options, tenant);
    }

    public static ITenantContext TenantFilial(int idFilial, int idCliente = 1)
        => new FakeTenantContext("FILIAL", idCliente, idFilial);

    public static ITenantContext TenantMatriz(int idCliente = 1)
        => new FakeTenantContext("MATRIZ", idCliente, null);

    public static ITenantContext TenantDeveloper()
        => new FakeTenantContext("DEVELOPER", null, null);
}

/// <summary>Tenant de teste sem dependência de IHttpContextAccessor.</summary>
public sealed class FakeTenantContext(
    string? tipoAcesso,
    int? idCliente,
    int? idFilial) : ITenantContext
{
    public string? TipoAcesso { get; } = tipoAcesso;
    public int? IdCliente { get; } = idCliente;
    public int? IdFilial { get; } = idFilial;
    public bool IsAdmin => TipoAcesso == "DEVELOPER";
    public bool IsEmpresaScope => TipoAcesso is "MATRIZ" or "DEVELOPER";
}
