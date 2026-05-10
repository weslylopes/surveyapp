using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("tipo_step")]
public class TipoStep
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("codigo")]
    [MaxLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Column("label")]
    [MaxLength(100)]
    public string Label { get; set; } = string.Empty;

    [Column("descricao")]
    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Column("icone")]
    [MaxLength(50)]
    public string? Icone { get; set; }

    [Column("requere_avaliacao")]
    public bool RequereAvaliacao { get; set; }

    [Column("requere_config")]
    public bool RequereConfig { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [Column("ordem")]
    public int Ordem { get; set; }
}