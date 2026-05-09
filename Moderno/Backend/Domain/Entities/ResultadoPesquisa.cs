using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

/// <summary>
/// Cabeçalho de uma sessão de pesquisa. Normalizado para suportar alto volume de inserções via QR Code.
/// O GUID é o identificador imutável usado em URLs de QR Code e links de acesso.
/// </summary>
[Table("resultado_pesquisa")]
public class ResultadoPesquisa
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("id_pesquisa")]
    [Required]
    public Guid IdPesquisa { get; set; }

    [Column("id_cliente")]
    [Required]
    public int IdCliente { get; set; }

    [Column("id_filial")]
    [Required]
    public int IdFilial { get; set; }

    /// <summary>Data e hora de início da sessão de avaliação.</summary>
    [Column("data_inicio")]
    public DateTime DataInicio { get; set; } = DateTime.UtcNow;

    /// <summary>Preenchido ao finalizar a sessão. Nulo indica pesquisa em andamento.</summary>
    [Column("data_fim")]
    public DateTime? DataFim { get; set; }

    /// <summary>Iniciado | EmProgresso | Concluido | Abandonado</summary>
    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "Iniciado";

    /// <summary>Origem: QrCode | Web | App</summary>
    [Column("origem")]
    [MaxLength(20)]
    public string Origem { get; set; } = "QrCode";

    /// <summary>Indicação/referência opcional (e.g., telefone para promoção).</summary>
    [Column("indicacao")]
    [MaxLength(255)]
    public string? Indicacao { get; set; }

    // Navigation properties
    public Pesquisa? Pesquisa { get; set; }
    public Cliente? Cliente { get; set; }
    public Filial? Filial { get; set; }
    public ICollection<RespostaPesquisa> Respostas { get; set; } = new List<RespostaPesquisa>();
}
