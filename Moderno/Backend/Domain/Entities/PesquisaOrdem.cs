using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

/// <summary>
/// Sequência de perguntas de uma Pesquisa (substitui a entidade legada "Ordem").
/// Permite que cada Pesquisa tenha sua própria ordem e tipo de avaliação por pergunta.
/// </summary>
[Table("pesquisa_ordem")]
public class PesquisaOrdem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_pesquisa")]
    [Required]
    public Guid IdPesquisa { get; set; }

    [Column("id_pergunta")]
    [Required]
    public int IdPergunta { get; set; }

    /// <summary>Posição na sequência de exibição (1-based).</summary>
    [Column("sequencia")]
    [Required]
    public int Sequencia { get; set; }

    /// <summary>Humor | Estrela | SimNao — Factory Pattern no frontend consumirá este campo.</summary>
    [Column("tipo_avalia")]
    [MaxLength(50)]
    [Required]
    public string TipoAvalia { get; set; } = string.Empty;

    /// <summary>Contexto opcional: ex. IdFuncionario para pesquisa de Humor.</summary>
    [Column("objeto")]
    [MaxLength(255)]
    public string? Objeto { get; set; }

    // Navigation properties
    public Pesquisa? Pesquisa { get; set; }
    public Pergunta? Pergunta { get; set; }
}
