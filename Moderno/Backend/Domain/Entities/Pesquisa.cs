using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

/// <summary>
/// Template de Pesquisa. Quando IdFilial é nulo, é a Pesquisa Default da Empresa,
/// visível automaticamente para todas as suas Filiais (herança de configuração).
/// </summary>
[Table("pesquisa")]
public class Pesquisa
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Empresa detentora. Nunca nulo — isolamento de tenant nível Empresa.</summary>
    [Column("id_cliente")]
    [Required]
    public int IdCliente { get; set; }

    /// <summary>
    /// Filial proprietária. Nulo = Pesquisa Default da Empresa.
    /// Filiais sem configuração própria herdam automaticamente esta pesquisa.
    /// </summary>
    [Column("id_filial")]
    public int? IdFilial { get; set; }

    [Column("nome")]
    [MaxLength(255)]
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Column("descricao")]
    [MaxLength(1000)]
    public string? Descricao { get; set; }

    /// <summary>Satisfacao | Humor | Estrelas</summary>
    [Column("tipo_pesquisa")]
    [MaxLength(50)]
    [Required]
    public string TipoPesquisa { get; set; } = string.Empty;

    /// <summary>
    /// GUID utilizado para geração do QR Code. Imutável após criação.
    /// Login de perfil AVALIACAO carrega a configuração da Filial via este GUID.
    /// </summary>
    [Column("qr_code_guid")]
    [Required]
    public Guid QrCodeGuid { get; set; } = Guid.NewGuid();

    [Column("criado_por")]
    [MaxLength(10)]
    [Required]
    public string CriadoPor { get; set; } = "FILIAL";

    [Column("ativa")]
    public bool Ativa { get; set; } = true;

    [Column("data_criacao")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [Column("data_inicio")]
    public DateTime? DataInicio { get; set; }

    [Column("data_fim")]
    public DateTime? DataFim { get; set; }

    // Navigation properties
    public Cliente? Cliente { get; set; }
    public Filial? Filial { get; set; }
    public ICollection<PesquisaOrdem> Ordens { get; set; } = new List<PesquisaOrdem>();
    public ICollection<ConfiguracaoPesquisaFilial> ConfiguracoesFiliais { get; set; } = new List<ConfiguracaoPesquisaFilial>();
    public ICollection<ResultadoPesquisa> Resultados { get; set; } = new List<ResultadoPesquisa>();
}
