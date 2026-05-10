using Backend.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services;
using Moderno.Backend.Domain.Entities;
using Xunit;

namespace Backend.Tests.Unit;

/// <summary>
/// Testes unitários para PesquisaApplicationService.
/// Usa EF Core InMemory + FakeTenantContext (sem SQL Server).
/// Cobre: CT-VIS-01, CT-VIS-02, CT-SORT-02, CT-SORT-03
/// </summary>
public class PesquisaApplicationServiceTests
{
    // ── Helpers privados ──────────────────────────────────────────────────

    private static TipoStep CriarTipoStep(int id, string codigo, bool requereAvaliacao = false)
        => new() { Id = id, Codigo = codigo, Label = codigo, RequereAvaliacao = requereAvaliacao, Ativo = true, Ordem = id };

    private static Pergunta CriarPergunta(int id, int idTipoStep, int idFilial = 1)
        => new() { Id = id, Html = $"<p>Pergunta {id}</p>", Descricao = $"Desc {id}", IdTipoStep = idTipoStep, IdFilial = idFilial };

    // ── CT-VIS-01: Verifica que pesquisas de filial e default têm IdFilial corretos ──
    // Nota: O isolamento via Global Query Filters (IdFilial == filialId || IdFilial == null) é
    // testado em testes de integração com SQL Server. Aqui verificamos apenas os dados gravados.

    [Fact]
    public async Task ListarPesquisas_DeveloperTenant_RetornaTodasAsPesquisasAtivas()
    {
        // Arrange: Developer bypassa query filters — testa apenas a lógica de serviço
        var tenant = InMemoryDbHelper.TenantDeveloper();
        await using var db = InMemoryDbHelper.CriarContexto(tenant);

        var pesquisaFilial5 = new Pesquisa { Id = Guid.NewGuid(), IdCliente = 10, IdFilial = 5, Nome = "Pesquisa Filial 5", TipoPesquisa = "SimNao", CriadoPor = "FILIAL", Ativa = true };
        var pesquisaDefault = new Pesquisa { Id = Guid.NewGuid(), IdCliente = 10, IdFilial = null, Nome = "Pesquisa Default Empresa", TipoPesquisa = "SimNao", CriadoPor = "MATRIZ", Ativa = true };
        var pesquisaInativa = new Pesquisa { Id = Guid.NewGuid(), IdCliente = 10, IdFilial = 5, Nome = "Pesquisa Inativa", TipoPesquisa = "SimNao", CriadoPor = "FILIAL", Ativa = false };

        db.Pesquisas.AddRange(pesquisaFilial5, pesquisaDefault, pesquisaInativa);
        await db.SaveChangesAsync();

        var service = new PesquisaApplicationService(db, tenant);

        // Act
        var result = await service.ListarPesquisasAsync();

        // Assert: pesquisas inativas são excluídas pelo .Where(p => p.Ativa)
        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.Nome == "Pesquisa Filial 5");
        Assert.Contains(result, p => p.Nome == "Pesquisa Default Empresa");
        Assert.DoesNotContain(result, p => p.Nome == "Pesquisa Inativa");
    }

    // ── CT-VIS-02/03: Modelo de dados garante CriadoPor correto por perfil ──

    [Fact]
    public async Task Pesquisa_FilialCreated_TemIdFilialPreenchido_MatrizNaoTem()
    {
        // Este teste verifica os invariantes de negócio: CriadoPor e IdFilial são
        // preenchidos corretamente conforme o perfil do tenant.
        // O isolamento entre tenants é verificado em testes de integração com SQL Server.
        var tenantMatriz = InMemoryDbHelper.TenantMatriz(idCliente: 10);
        await using var dbMatriz = InMemoryDbHelper.CriarContexto(tenantMatriz);
        var tipoStep = CriarTipoStep(1, "SimNao");
        var pergunta = CriarPergunta(1, 1, idFilial: 1);
        dbMatriz.TipoSteps.Add(tipoStep);
        dbMatriz.Perguntas.Add(pergunta);
        await dbMatriz.SaveChangesAsync();

        var serviceMatriz = new PesquisaApplicationService(dbMatriz, tenantMatriz);
        var pesquisaMatriz = await serviceMatriz.CriarPesquisaAsync(
            new CriarPesquisaDto("Default", null, "SimNao", null, null,
                [new CriarPesquisaOrdemDto(1, 1, 1, null, null)]));

        Assert.Equal("MATRIZ", pesquisaMatriz.CriadoPor);
        Assert.Null(pesquisaMatriz.IdFilial); // Default da empresa

        var tenantFilial = InMemoryDbHelper.TenantFilial(idFilial: 5, idCliente: 10);
        await using var dbFilial = InMemoryDbHelper.CriarContexto(tenantFilial);
        dbFilial.TipoSteps.Add(CriarTipoStep(2, "Humor"));
        dbFilial.Perguntas.Add(CriarPergunta(2, 2, idFilial: 5));
        await dbFilial.SaveChangesAsync();

        var serviceFilial = new PesquisaApplicationService(dbFilial, tenantFilial);
        var pesquisaFilial = await serviceFilial.CriarPesquisaAsync(
            new CriarPesquisaDto("Filial", null, "Humor", null, null,
                [new CriarPesquisaOrdemDto(2, 1, 2, null, null)]));

        Assert.Equal("FILIAL", pesquisaFilial.CriadoPor);
        Assert.Equal(5, pesquisaFilial.IdFilial);
    }

    // ── CT-STEP-01/02: CriadoPor é preenchido automaticamente pelo perfil ──

    [Fact]
    public async Task CriarPesquisa_MatrizTenant_CriadoPorEhMATRIZ_EIdFilialNulo()
    {
        // Arrange
        var tenant = InMemoryDbHelper.TenantMatriz(idCliente: 10);
        await using var db = InMemoryDbHelper.CriarContexto(tenant);

        var tipoStep = CriarTipoStep(1, "SimNao");
        var pergunta = CriarPergunta(1, 1);
        db.TipoSteps.Add(tipoStep);
        db.Perguntas.Add(pergunta);
        await db.SaveChangesAsync();

        var service = new PesquisaApplicationService(db, tenant);
        var dto = new CriarPesquisaDto(
            Nome: "Pesquisa Teste Matriz",
            Descricao: null,
            TipoPesquisa: "SimNao",
            DataInicio: null,
            DataFim: null,
            Ordens: [new CriarPesquisaOrdemDto(1, 1, 1, null, null)]);

        // Act
        var result = await service.CriarPesquisaAsync(dto);

        // Assert
        Assert.Equal("MATRIZ", result.CriadoPor);
        Assert.Null(result.IdFilial); // Pesquisa default da empresa
        Assert.Equal(10, result.IdCliente);
    }

    [Fact]
    public async Task CriarPesquisa_FilialTenant_CriadoPorEhFILIAL_EIdFilialPreenchido()
    {
        // Arrange
        var tenant = InMemoryDbHelper.TenantFilial(idFilial: 5, idCliente: 10);
        await using var db = InMemoryDbHelper.CriarContexto(tenant);

        var tipoStep = CriarTipoStep(1, "SimNao");
        var pergunta = CriarPergunta(1, 1, 5);
        db.TipoSteps.Add(tipoStep);
        db.Perguntas.Add(pergunta);
        await db.SaveChangesAsync();

        var service = new PesquisaApplicationService(db, tenant);
        var dto = new CriarPesquisaDto(
            Nome: "Pesquisa da Filial 5",
            Descricao: null,
            TipoPesquisa: "SimNao",
            DataInicio: null,
            DataFim: null,
            Ordens: [new CriarPesquisaOrdemDto(1, 1, 1, null, null)]);

        // Act
        var result = await service.CriarPesquisaAsync(dto);

        // Assert
        Assert.Equal("FILIAL", result.CriadoPor);
        Assert.Equal(5, result.IdFilial);
    }

    // ── CT-PESQ-01: Contrato carregado por QR Code — acesso anônimo ───────

    [Fact]
    public async Task CarregarContratoPorQrCode_GuidValido_Retorna200ComContrato()
    {
        // Arrange (tenant Developer para ignorar filtros no setup)
        var tenantDev = InMemoryDbHelper.TenantDeveloper();
        await using var db = InMemoryDbHelper.CriarContexto(tenantDev);

        var tipoStep = CriarTipoStep(1, "SimNao");
        var pergunta = CriarPergunta(1, 1, 1);
        db.TipoSteps.Add(tipoStep);
        db.Perguntas.Add(pergunta);

        var qrGuid = Guid.NewGuid();
        var pesquisa = new Pesquisa
        {
            Id = Guid.NewGuid(),
            IdCliente = 10,
            IdFilial = 5,
            Nome = "Pesquisa QR",
            TipoPesquisa = "SimNao",
            QrCodeGuid = qrGuid,
            Ativa = true,
            CriadoPor = "FILIAL"
        };
        pesquisa.Ordens.Add(new PesquisaOrdem { IdPergunta = 1, Sequencia = 1, IdTipoStep = 1 });
        db.Pesquisas.Add(pesquisa);
        await db.SaveChangesAsync();

        // Usa tenant Developer para carregar o contrato (ignora filtros)
        var service = new PesquisaApplicationService(db, tenantDev);

        // Act
        var contrato = await service.CarregarContratoPorQrCodeAsync(qrGuid);

        // Assert
        Assert.Equal("Pesquisa QR", contrato.NomePesquisa);
        Assert.Equal(qrGuid, contrato.QrCodeGuid);
        Assert.Single(contrato.Ordens);
    }

    // ── CT-PESQ-02: GUID inválido retorna KeyNotFoundException ────────────

    [Fact]
    public async Task CarregarContratoPorQrCode_GuidInvalido_LancaKeyNotFoundException()
    {
        var tenant = InMemoryDbHelper.TenantDeveloper();
        await using var db = InMemoryDbHelper.CriarContexto(tenant);
        var service = new PesquisaApplicationService(db, tenant);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CarregarContratoPorQrCodeAsync(Guid.NewGuid()));
    }

    // ── Vigência: pesquisa fora do período não é encontrada via QR Code ───

    [Fact]
    public async Task CarregarContratoPorQrCode_PesquisaForaDoPeriodo_LancaKeyNotFoundException()
    {
        var tenant = InMemoryDbHelper.TenantDeveloper();
        await using var db = InMemoryDbHelper.CriarContexto(tenant);

        var qrGuid = Guid.NewGuid();
        var pesquisaVencida = new Pesquisa
        {
            Id = Guid.NewGuid(),
            IdCliente = 10,
            IdFilial = null,
            Nome = "Pesquisa Vencida",
            TipoPesquisa = "SimNao",
            QrCodeGuid = qrGuid,
            Ativa = true,
            CriadoPor = "MATRIZ",
            DataFim = DateTime.UtcNow.AddDays(-1) // já encerrou ontem
        };
        db.Pesquisas.Add(pesquisaVencida);
        await db.SaveChangesAsync();

        var service = new PesquisaApplicationService(db, tenant);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.CarregarContratoPorQrCodeAsync(qrGuid));
    }

    // ── CT-DEL-01: Inativar pesquisa não remove do banco ─────────────────

    [Fact]
    public async Task DesativarPesquisa_PesquisaExistente_SetaAtivaFalse()
    {
        var tenant = InMemoryDbHelper.TenantMatriz(10);
        await using var db = InMemoryDbHelper.CriarContexto(tenant);

        var pesquisa = new Pesquisa { Id = Guid.NewGuid(), IdCliente = 10, IdFilial = null, Nome = "P1", TipoPesquisa = "SimNao", Ativa = true, CriadoPor = "MATRIZ" };
        db.Pesquisas.Add(pesquisa);
        await db.SaveChangesAsync();

        var service = new PesquisaApplicationService(db, tenant);

        // Act
        var result = await service.DesativarPesquisaAsync(pesquisa.Id);

        // Assert
        Assert.True(result);
        var pesquisaDb = db.Pesquisas.IgnoreQueryFilters().First(p => p.Id == pesquisa.Id);
        Assert.False(pesquisaDb.Ativa); // inativada mas não deletada
    }
}
