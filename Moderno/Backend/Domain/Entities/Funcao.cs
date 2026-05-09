using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("funcao")]
public class Funcao
{
    [Key]
    [Column("idfuncao")]
    public int IdFuncao { get; set; }

    [Column("idfilial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("idcliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [Column("nome")]
    [MaxLength(100)]
    public string? Nome { get; set; }

    [Column("inativo")]
    public bool Inativo { get; set; }
}
