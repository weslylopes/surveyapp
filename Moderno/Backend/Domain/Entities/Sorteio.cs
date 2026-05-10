using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("sorteio")]
public class Sorteio
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_filial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [Column("titulo")]
    [MaxLength(255)]
    public string Titulo { get; set; } = string.Empty;

    [Column("descricao")]
    [MaxLength(1000)]
    public string? Descricao { get; set; }

    [Column("imagem")]
    public string? Imagem { get; set; }

    [Column("label_campo")]
    [MaxLength(100)]
    public string LabelCampo { get; set; } = "CPF";

    [Column("tipo_campo")]
    [MaxLength(20)]
    public string TipoCampo { get; set; } = "texto";

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [Column("data_criacao")]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}