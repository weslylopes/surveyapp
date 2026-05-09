using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("produtos")]
public class Produto
{
    [Key]
    [Column("codigo")]
    public int Codigo { get; set; }

    [Column("descricao")]
    [MaxLength(255)]
    public string? Descricao { get; set; }
}
