using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("ordem")]
public class Ordem
{
    [Key]
    [Column("idordem")]
    public int IdOrdem { get; set; }

    [Column("definicao")]
    [MaxLength(255)]
    public string? Definicao { get; set; }

    [Column("sequencia")]
    public int Sequencia { get; set; }

    [Column("idfilial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("idpergunta")]
    public int IdPergunta { get; set; }

    [ForeignKey(nameof(IdPergunta))]
    public Pergunta? Pergunta { get; set; }

    [Column("tipoavalia")]
    [MaxLength(30)]
    public string? TipoAvalia { get; set; }

    [Column("objeto")]
    [MaxLength(50)]
    public string? Objeto { get; set; }
}
