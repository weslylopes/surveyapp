using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

/// <summary>
/// Configuração específica de uma Pesquisa para uma Filial.
/// Se a Filial não possui configuração própria, o sistema herda a Pesquisa Default da Empresa.
/// Esta tabela representa o "override" da Filial sobre o template da Empresa.
/// </summary>
[Table("configuracao_pesquisa_filial")]
public class ConfiguracaoPesquisaFilial
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_filial")]
    [Required]
    public int IdFilial { get; set; }

    [Column("id_pesquisa")]
    [Required]
    public Guid IdPesquisa { get; set; }

    /// <summary>
    /// Quando verdadeiro: respostas são salvas incrementalmente (passo a passo, POST por pergunta).
    /// Quando falso: respostas são salvas atomicamente ao final da pesquisa (bulk POST).
    /// </summary>
    [Column("salvamento_incremental")]
    public bool SalvamentoIncremental { get; set; } = false;

    /// <summary>Tempo máximo em minutos para concluir a pesquisa. Nulo = sem limite.</summary>
    [Column("timeout_minutos")]
    public int? TimeoutMinutos { get; set; }

    [Column("ativa")]
    public bool Ativa { get; set; } = true;

    [Column("data_configuracao")]
    public DateTime DataConfiguracao { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Filial? Filial { get; set; }
    public Pesquisa? Pesquisa { get; set; }
}
