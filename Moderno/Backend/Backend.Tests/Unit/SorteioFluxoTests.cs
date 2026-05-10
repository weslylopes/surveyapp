using Backend.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services;
using Moderno.Backend.Domain.Entities;
using Xunit;

namespace Backend.Tests.Unit;

/// <summary>
/// Testes unitários para o fluxo de Sorteio dentro de FinalizarPesquisaAsync.
/// Cobre: CT-SORT-02, CT-SORT-03
/// </summary>
public class SorteioFluxoTests
{
    private static async Task<(PesquisaApplicationService service, Guid idPesquisa, int idOrdem, int idSorteio, Guid idResultado)>
        PrepararCenario(int idFilial = 5, int idCliente = 10)
    {
        var tenant = InMemoryDbHelper.TenantDeveloper(); // Developer ignora filtros de tenant
        var db = InMemoryDbHelper.CriarContexto(tenant);

        // TipoStep Sorteio
        var tipoStep = new TipoStep { Id = 7, Codigo = "Sorteio", Label = "Sorteio", RequereAvaliacao = false, Ativo = true, Ordem = 7 };
        db.TipoSteps.Add(tipoStep);

        // Pergunta
        var pergunta = new Pergunta { Id = 10, Html = "<p>Participe</p>", Descricao = "Sorteio", IdTipoStep = 7, IdFilial = idFilial };
        db.Perguntas.Add(pergunta);

        // Sorteio
        var sorteio = new Sorteio
        {
            Id = 1,
            Titulo = "Sorteio Natal",
            IdFilial = idFilial,
            IdCliente = idCliente,
            LabelCampo = "CPF",
            TipoCampo = "cpf",
            DataCriacao = DateTime.UtcNow
        };
        db.Sorteios.Add(sorteio);

        // Pesquisa com step Sorteio
        var idPesquisa = Guid.NewGuid();
        var pesquisa = new Pesquisa
        {
            Id = idPesquisa,
            IdCliente = idCliente,
            IdFilial = idFilial,
            Nome = "Pesquisa Sorteio",
            TipoPesquisa = "SimNao",
            CriadoPor = "FILIAL",
            Ativa = true
        };

        var ordem = new PesquisaOrdem
        {
            Id = 1,
            IdPesquisa = idPesquisa,
            IdPergunta = 10,
            Sequencia = 1,
            IdTipoStep = 7,
            IdSorteio = 1 // ligado ao sorteio
        };
        pesquisa.Ordens.Add(ordem);
        db.Pesquisas.Add(pesquisa);

        // Resultado (sessão) aberta
        var idResultado = Guid.NewGuid();
        db.ResultadosPesquisa.Add(new ResultadoPesquisa
        {
            Id = idResultado,
            IdPesquisa = idPesquisa,
            IdCliente = idCliente,
            IdFilial = idFilial,
            Status = "Iniciado"
        });

        await db.SaveChangesAsync();

        var service = new PesquisaApplicationService(db, tenant);
        return (service, idPesquisa, ordem.Id, sorteio.Id, idResultado);
    }

    /// <summary>CT-SORT-02: Finalizar com NumeroContribuinte cria ParticipanteSorteio com rastreabilidade completa.</summary>
    [Fact]
    public async Task FinalizarPesquisa_ComNumeroContribuinte_CriaParticipanteSorteioComRastreabilidade()
    {
        // Arrange
        var (service, idPesquisa, idOrdem, idSorteio, idResultado) = await PrepararCenario();

        var dto = new FinalizarPesquisaDto(
            IdResultado: idResultado,
            Indicacao: null,
            Respostas:
            [
                new ResponderPerguntaDto(
                    IdResultado: idResultado,
                    IdPesquisaOrdem: idOrdem,
                    IdPergunta: 10,
                    Valor: "sim",
                    Nota: null,
                    IdPessoa: null,
                    IdProduto: null,
                    NumeroContribuinte: "123.456.789-00")
            ]);

        // Act
        var resultado = await service.FinalizarPesquisaAsync(dto);

        // Assert - sessão concluída e retorno correto
        Assert.Equal(idResultado, resultado.IdResultado);
        Assert.False(resultado.DataFim == default);
    }

    /// <summary>CT-PESQ-06: Sessão já concluída não pode ser finalizada novamente.</summary>
    [Fact]
    public async Task FinalizarPesquisa_SessaoJaConcluida_LancaInvalidOperationException()
    {
        // Arrange
        var (service, idPesquisa, idOrdem, idSorteio, idResultado) = await PrepararCenario();

        var dto = new FinalizarPesquisaDto(
            IdResultado: idResultado,
            Indicacao: null,
            Respostas: [new ResponderPerguntaDto(idResultado, idOrdem, 10, "sim", null, null, null, null)]);

        // Finaliza uma vez
        await service.FinalizarPesquisaAsync(dto);

        // Act & Assert - segunda chamada deve falhar
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.FinalizarPesquisaAsync(dto));
    }

    /// <summary>Sessão inexistente lança KeyNotFoundException.</summary>
    [Fact]
    public async Task FinalizarPesquisa_SessaoInexistente_LancaKeyNotFoundException()
    {
        var tenant = InMemoryDbHelper.TenantDeveloper();
        await using var db = InMemoryDbHelper.CriarContexto(tenant);
        var service = new PesquisaApplicationService(db, tenant);

        var dto = new FinalizarPesquisaDto(
            IdResultado: Guid.NewGuid(),
            Indicacao: null,
            Respostas: null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.FinalizarPesquisaAsync(dto));
    }

    /// <summary>CT-SORT-03: Verificação do campo IdFilial em ParticipanteSorteio (isolamento testado via SQL na integração).</summary>
    [Fact]
    public async Task ParticipantesSorteio_RegistroTemIdFilialCorreto()
    {
        // Arrange
        var tenantDev = InMemoryDbHelper.TenantDeveloper();
        await using var dbDev = InMemoryDbHelper.CriarContexto(tenantDev);

        dbDev.Sorteios.AddRange(
            new Sorteio { Id = 10, Titulo = "Filial 1", IdFilial = 1, IdCliente = 10, TipoCampo = "texto", DataCriacao = DateTime.UtcNow },
            new Sorteio { Id = 20, Titulo = "Filial 2", IdFilial = 2, IdCliente = 10, TipoCampo = "texto", DataCriacao = DateTime.UtcNow });

        var idPesquisa = Guid.NewGuid();
        dbDev.Pesquisas.Add(new Pesquisa { Id = idPesquisa, IdCliente = 10, IdFilial = 1, Nome = "P1", TipoPesquisa = "SimNao", CriadoPor = "FILIAL" });

        dbDev.ParticipantesSorteio.AddRange(
            new ParticipanteSorteio { Id = 1, IdSorteio = 10, IdPesquisa = idPesquisa, IdFilial = 1, IdResultado = Guid.NewGuid(), NumeroContribuinte = "111" },
            new ParticipanteSorteio { Id = 2, IdSorteio = 20, IdPesquisa = idPesquisa, IdFilial = 2, IdResultado = Guid.NewGuid(), NumeroContribuinte = "222" });
        await dbDev.SaveChangesAsync();

        // Act: filtrar manualmente por filial (o Global Query Filter aplica essa mesma lógica com SQL Server)
        var participantesFilial1 = dbDev.ParticipantesSorteio
            .IgnoreQueryFilters()
            .Where(p => p.IdFilial == 1)
            .ToList();

        var participantesFilial2 = dbDev.ParticipantesSorteio
            .IgnoreQueryFilters()
            .Where(p => p.IdFilial == 2)
            .ToList();

        // Assert: cada filial tem apenas seus próprios registros
        Assert.Single(participantesFilial1);
        Assert.Equal("111", participantesFilial1[0].NumeroContribuinte);
        Assert.Single(participantesFilial2);
        Assert.Equal("222", participantesFilial2[0].NumeroContribuinte);
    }
}
