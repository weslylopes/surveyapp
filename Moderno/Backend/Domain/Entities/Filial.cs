using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("filial")]
public class Filial
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [NotMapped]
    public int IdFilial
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
    [MaxLength(50)]
    public string? Cidade { get; set; }

    [Column("rg")]
    [MaxLength(30)]
    public string? Rg { get; set; }

    [Column("cpf_cnpj")]
    [MaxLength(30)]
    public string? CpfCnpj { get; set; }

    [Column("datacadastro")]
    public DateTime DataCadastro { get; set; }

    [Column("terminal")]
    [MaxLength(20)]
    public string? Terminal { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [ForeignKey(nameof(IdCliente))]
    public Cliente? Cliente { get; set; }

    [Column("numero")]
    [MaxLength(30)]
    public string? Numero { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string? Status { get; set; }

    [Column("estado")]
    [MaxLength(2)]
    public string? Estado { get; set; }

    [Column("fonte")]
    [MaxLength(20)]
    public string? Fonte { get; set; }

    [Column("loopimport")]
    [MaxLength(20)]
    public string? LoopImport { get; set; }

    [Column("loopexport")]
    [MaxLength(20)]
    public string? LoopExport { get; set; }

    [Column("timeimport")]
    [MaxLength(20)]
    public string? TimeImport { get; set; }

    [Column("timeexport")]
    [MaxLength(20)]
    public string? TimeExport { get; set; }

    public ICollection<Funcionario> Funcionarios { get; set; } = new List<Funcionario>();
    public ICollection<MLogin> Logins { get; set; } = new List<MLogin>();
    public ICollection<Ordem> Ordens { get; set; } = new List<Ordem>();
    public ICollection<Pergunta> Perguntas { get; set; } = new List<Pergunta>();
    public ICollection<Principal> Principais { get; set; } = new List<Principal>();
    public ICollection<Promocao> Promocoes { get; set; } = new List<Promocao>();
    public ICollection<Funcao> Funcoes { get; set; } = new List<Funcao>();
}
