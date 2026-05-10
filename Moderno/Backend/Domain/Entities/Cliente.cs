using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("cliente")]
public class Cliente
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [NotMapped]
    public int IdCliente
    {
        get => Id;
        set => Id = value;
    }

    [Column("razaosocial")]
    [MaxLength(255)]
    public string? RazaoSocial { get; set; }

    [Column("nomefantasia")]
    [MaxLength(255)]
    public string? NomeFantasia { get; set; }

    [Column("ramoatividade")]
    [MaxLength(255)]
    public string? RamoAtividade { get; set; }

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

    [Column("cpf_cnpj")]
    [MaxLength(30)]
    public string? CpfCnpj { get; set; }

    [Column("datacadastro")]
    public DateTime DataCadastro { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string? Status { get; set; }

    [Column("foto")]
    [MaxLength(255)]
    public string? Foto { get; set; }

    [Column("ipservidor")]
    [MaxLength(255)]
    public string? IpServidor { get; set; }

    [Column("porta")]
    [MaxLength(20)]
    public string? Porta { get; set; }

    public ICollection<Filial> Filiais { get; set; } = new List<Filial>();
    public ICollection<Funcionario> Funcionarios { get; set; } = new List<Funcionario>();
    public ICollection<MLogin> Logins { get; set; } = new List<MLogin>();
    public ICollection<Principal> Principais { get; set; } = new List<Principal>();
    public ICollection<Promocao> Promocoes { get; set; } = new List<Promocao>();
    public ICollection<Funcao> Funcoes { get; set; } = new List<Funcao>();
}
