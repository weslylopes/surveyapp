using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

/// <summary>
/// Resposta individual de uma pergunta dentro de uma sessão de pesquisa.
/// Normalizado para suportar alto volume de inserções rápidas (QR Code).
/// Índices em IdResultado e IdPergunta garantem performance em analytics.
/// </summary>
[Table("resposta_pesquisa")]
public class RespostaPesquisa
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("id_resultado")]
    [Required]
    public Guid IdResultado { get; set; }

    [Column("id_pergunta")]
    [Required]
    public int IdPergunta { get; set; }

    [Column("id_pesquisa_ordem")]
    [Required]
    public int IdPesquisaOrdem { get; set; }

    /// <summary>
    /// Valor genérico da resposta: "Positivo"/"Negativo" (Satisfação), GUID do funcionário (Humor),
    /// ou "1"-"5" (Estrelas). Flexível para novos tipos sem migração de schema.
    /// </summary>
    [Column("valor")]
    [MaxLength(255)]
    public string? Valor { get; set; }

    /// <summary>Nota numérica extraída de 'Valor' quando o tipo é Estrelas (1-5).</summary>
    [Column("nota")]
    public int? Nota { get; set; }

    [Column("id_pessoa")]
    public int? IdPessoa { get; set; }

    [NotMapped]
    public int? IdFuncionario
    {
        get => IdPessoa;
        set => IdPessoa = value;
    }

    [Column("id_produto")]
    public int? IdProduto { get; set; }

    [Column("data_resposta")]
    public DateTime DataResposta { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ResultadoPesquisa? Resultado { get; set; }
    public Pergunta? Pergunta { get; set; }
    public PesquisaOrdem? PesquisaOrdem { get; set; }
    public Funcionario? Pessoa { get; set; }
    public Produto? Produto { get; set; }
}
