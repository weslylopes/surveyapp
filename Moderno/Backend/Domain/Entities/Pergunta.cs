using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("pergunta")]
public class Pergunta
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [NotMapped]
    public int IdPergunta
    {
        get => Id;
        set => Id = value;
    }

    [Column("html")]
    public string? Html { get; set; }

    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("id_filial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("id_tipo_step")]
    public int IdTipoStep { get; set; }

    [ForeignKey(nameof(IdTipoStep))]
    public TipoStep? TipoStep { get; set; }

    public ICollection<Ordem> Ordens { get; set; } = new List<Ordem>();
}
