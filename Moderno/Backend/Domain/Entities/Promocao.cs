using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("promocao")]
public class Promocao
{
    [Key]
    [Column("idpromocao")]
    public int IdPromocao { get; set; }

    [Column("telefone")]
    [MaxLength(30)]
    public string? Telefone { get; set; }

    [Column("data")]
    public DateTime Data { get; set; }

    [Column("id_filial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }
}
