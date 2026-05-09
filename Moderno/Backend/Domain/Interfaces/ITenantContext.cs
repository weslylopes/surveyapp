namespace Moderno.Backend.Domain.Interfaces;

/// <summary>
/// Fornece o contexto do tenant atual extraído do JWT.
/// Toda consulta ao banco deve passar por este filtro — sem exceções.
/// </summary>
public interface ITenantContext
{
    /// <summary>Perfil de acesso: DEVELOPER, MATRIZ, FILIAL, AVALIACAO</summary>
    string? TipoAcesso { get; }

    /// <summary>ID da Empresa (Cliente) presente no token. Nulo para DEVELOPER.</summary>
    int? IdCliente { get; }

    /// <summary>ID da Filial presente no token. Nulo para MATRIZ e DEVELOPER.</summary>
    int? IdFilial { get; }

    /// <summary>Retorna verdadeiro apenas para perfil DEVELOPER.</summary>
    bool IsAdmin { get; }

    /// <summary>Retorna verdadeiro se é MATRIZ ou DEVELOPER (acesso a dados de toda a empresa).</summary>
    bool IsEmpresaScope { get; }
}
