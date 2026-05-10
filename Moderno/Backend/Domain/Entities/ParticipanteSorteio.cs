using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Moderno.Backend.Domain.Entities;

[Table("participante_sorteio")]
public class ParticipanteSorteio
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_sorteio")]
    public int IdSorteio { get; set; }

    [ForeignKey(nameof(IdSorteio))]
    public Sorteio? Sorteio { get; set; }

    [Column("id_pesquisa")]
    public Guid IdPesquisa { get; set; }

    [ForeignKey(nameof(IdPesquisa))]
    public Pesquisa? Pesquisa { get; set; }

    [Column("id_filial")]
    public int IdFilial { get; set; }

    [ForeignKey(nameof(IdFilial))]
    public Filial? Filial { get; set; }

    [Column("id_resultado")]
    public Guid IdResultado { get; set; }

    [ForeignKey(nameof(IdResultado))]
    public ResultadoPesquisa? Resultado { get; set; }

    [Column("numero_contribuinte")]
    [MaxLength(100)]
    public string NumeroContribuinte { get; set; } = string.Empty;

    [Column("data_participacao")]
    public DateTime DataParticipacao { get; set; } = DateTime.UtcNow;
}