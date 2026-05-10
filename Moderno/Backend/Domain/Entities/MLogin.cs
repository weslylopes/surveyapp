using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("login")]
public class MLogin
{
    [Key]
    [Column("idlogin")]
    public int IdLogin { get; set; }

    [Column("loginnome")]
    [MaxLength(100)]
    public string? LoginNome { get; set; }

    [Column("senha")]
    [MaxLength(255)]
    public string? Senha { get; set; }

    [Column("tipoacesso")]
    [MaxLength(50)]
    public string? TipoAcesso { get; set; }

    [Column("idavalia")]
    public int IdAvalia { get; set; }

    [Column("id_filial")]
    public int? IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("id_cliente")]
    public int? IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }
}
