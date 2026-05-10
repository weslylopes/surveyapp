using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("produto")]
public class Produto
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [NotMapped]
    public int Codigo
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

    [Column("id_tipo")]
    public int? IdTipo { get; set; }

    [ForeignKey(nameof(IdTipo))]
    public Funcao? Tipo { get; set; }

    [Column("nome")]
    [MaxLength(255)]
    public string? Nome { get; set; }

    [Column("descricao")]
    [MaxLength(255)]
    public string? Descricao { get; set; }

    [Column("imagem")]
    public string? Imagem { get; set; }

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [Column("deletado")]
    public bool Deletado { get; set; }
}
