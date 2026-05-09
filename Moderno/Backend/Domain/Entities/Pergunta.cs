using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("pergunta")]
public class Pergunta
{
    [Key]
    [Column("idpergunta")]
    public int IdPergunta { get; set; }

    [Column("html")]
    public string? Html { get; set; }

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("idfilial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    public ICollection<Ordem> Ordens { get; set; } = new List<Ordem>();
}
