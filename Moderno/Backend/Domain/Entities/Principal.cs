using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("principal")]
public class Principal
{
    [Key]
    [Column("idprincipal")]
    public int IdPrincipal { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [Column("id_filial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("idobjeto")]
    public int IdObjeto { get; set; }

    [Column("data")]
    public DateTime Data { get; set; }

    [Column("objeto")]
    [MaxLength(50)]
    public string? Objeto { get; set; }

    [Column("tipopesquisa")]
    [MaxLength(50)]
    public string? TipoPesquisa { get; set; }

    [Column("nota")]
    [MaxLength(10)]
    public string? Nota { get; set; }

    [Column("indicacao")]
    [MaxLength(10)]
    public string? Indicacao { get; set; }
}
