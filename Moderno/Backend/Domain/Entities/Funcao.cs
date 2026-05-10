using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("funcao")]
public class Funcao
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [NotMapped]
    public int IdFuncao
    {
        get => Id;
        set => Id = value;
    }

    [Column("id_filial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [Column("nome")]
    [MaxLength(100)]
    public string? Nome { get; set; }

    [Column("contexto")]
    [MaxLength(20)]
    public string Contexto { get; set; } = "Pessoa";

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [NotMapped]
    public bool Inativo
    {
        get => !Ativo;
        set => Ativo = !value;
    }
}
