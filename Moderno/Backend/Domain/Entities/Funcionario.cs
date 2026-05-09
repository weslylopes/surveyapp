using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("funcionario")]
public class Funcionario
{
    [Key]
    [Column("idfuncionario")]
    public int IdFuncionario { get; set; }

    [Column("idcliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [Column("nome")]
    [MaxLength(255)]
    public string? Nome { get; set; }

    [Column("profissao")]
    [MaxLength(100)]
    public string? Profissao { get; set; }

    [Column("endereco")]
    [MaxLength(255)]
    public string? Endereco { get; set; }

    [Column("bairro")]
    [MaxLength(255)]
    public string? Bairro { get; set; }

    [Column("cidade")]
    [MaxLength(255)]
    public string? Cidade { get; set; }

    [Column("login")]
    [MaxLength(100)]
    public string? Login { get; set; }

    [Column("senha")]
    [MaxLength(255)]
    public string? Senha { get; set; }

    [Column("rg")]
    [MaxLength(30)]
    public string? Rg { get; set; }

    [Column("cpf")]
    [MaxLength(30)]
    public string? Cpf { get; set; }

    [Column("datanascimento")]
    public DateTime DataNascimento { get; set; }

    [Column("foto")]
    [MaxLength(255)]
    public string? Foto { get; set; }

    [Column("estado")]
    [MaxLength(2)]
    public string? Estado { get; set; }

    [Column("idfilial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("sobrenome")]
    [MaxLength(255)]
    public string? Sobrenome { get; set; }

    [Column("funcao")]
    [MaxLength(100)]
    public string? Funcao { get; set; }

    [Column("horaentrada")]
    [MaxLength(10)]
    public string? HoraEntrada { get; set; }

    [Column("horasaida")]
    [MaxLength(10)]
    public string? HoraSaida { get; set; }

    [Column("deletado")]
    public bool Deletado { get; set; }

    [Column("imgtext", TypeName = "nvarchar(max)")]
    public string? ImgText { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string? Status { get; set; }
}
