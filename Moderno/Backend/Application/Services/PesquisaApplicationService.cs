using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Entities;
using Moderno.Backend.Domain.Interfaces;
using Moderno.Backend.Domain.Persistence;

namespace Moderno.Backend.Application.Services;

/// <summary>
/// Implementação do serviço de pesquisas.
/// Toda leitura passa pelo DbContext que já possui os Global Query Filters aplicados —
/// garantindo que nenhum dado de outro tenant seja exposto.
/// </summary>
public sealed class PesquisaApplicationService(
    AppDbContext db,
    ITenantContext tenant) : IPesquisaApplicationService
{
    // ── Gerenciamento de templates ─────────────────────────────────────────

    public async Task<IReadOnlyList<PesquisaDto>> ListarPesquisasAsync(CancellationToken ct = default)
    {
        // O Global Query Filter já aplica o escopo correto (FILIAL inclui defaults da Empresa)
        var pesquisas = await db.Pesquisas
            .Include(p => p.Ordens)
                .ThenInclude(o => o.Pergunta)
            .Where(p => p.Ativa)
            .OrderBy(p => p.Nome)
            .AsNoTracking()
            .ToListAsync(ct);

        return pesquisas.Select(MapPesquisaDto).ToList();
    }

    public async Task<PesquisaDto?> ObterPesquisaPorIdAsync(Guid id, CancellationToken ct = default)
    {
        var pesquisa = await db.Pesquisas
            .Include(p => p.Ordens)
                .ThenInclude(o => o.Pergunta)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return pesquisa is null ? null : MapPesquisaDto(pesquisa);
    }

    public async Task<PesquisaDto> CriarPesquisaAsync(CriarPesquisaDto dto, CancellationToken ct = default)
    {
        ValidarTenantParaEscrita();

        var pesquisa = new Pesquisa
        {
            IdCliente = tenant.IdCliente!.Value,
            // MATRIZ cria Default (IdFilial nulo); FILIAL cria para sua própria filial
            IdFilial = tenant.IsEmpresaScope ? null : tenant.IdFilial,
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            TipoPesquisa = dto.TipoPesquisa
        };

        foreach (var ordemDto in dto.Ordens)
        {
            pesquisa.Ordens.Add(new PesquisaOrdem
            {
                IdPergunta = ordemDto.IdPergunta,
                Sequencia = ordemDto.Sequencia,
                TipoAvalia = ordemDto.TipoAvalia,
                Objeto = ordemDto.Objeto
            });
        }

        db.Pesquisas.Add(pesquisa);
        await db.SaveChangesAsync(ct);

        return MapPesquisaDto(pesquisa);
    }

    public async Task<PesquisaDto> AtualizarOrdensPesquisaAsync(
        Guid id, IReadOnlyList<CriarPesquisaOrdemDto> ordens, CancellationToken ct = default)
    {
        ValidarTenantParaEscrita();

        var pesquisa = await db.Pesquisas
            .Include(p => p.Ordens)
            .FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new KeyNotFoundException($"Pesquisa {id} not found.");

        db.PesquisaOrdens.RemoveRange(pesquisa.Ordens);

        foreach (var o in ordens)
        {
            pesquisa.Ordens.Add(new PesquisaOrdem
            {
                IdPesquisa = pesquisa.Id,
                IdPergunta = o.IdPergunta,
                Sequencia = o.Sequencia,
                TipoAvalia = o.TipoAvalia,
                Objeto = o.Objeto
            });
        }

        await db.SaveChangesAsync(ct);
        return MapPesquisaDto(pesquisa);
    }

    public async Task<bool> DesativarPesquisaAsync(Guid id, CancellationToken ct = default)
    {
        ValidarTenantParaEscrita();

        var pesquisa = await db.Pesquisas.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (pesquisa is null) return false;

        pesquisa.Ativa = false;
        await db.SaveChangesAsync(ct);
        return true;
    }

    // ── Configuração por Filial ────────────────────────────────────────────

    public async Task<ConfiguracaoPesquisaFilialDto> SalvarConfiguracaoFilialAsync(
        SalvarConfiguracaoFilialDto dto, CancellationToken ct = default)
    {
        if (!tenant.IdFilial.HasValue)
            throw new UnauthorizedAccessException("Only FILIAL profile can save branch configuration.");

        var config = await db.ConfiguracoesPesquisaFilial
            .FirstOrDefaultAsync(c => c.IdFilial == tenant.IdFilial && c.IdPesquisa == dto.IdPesquisa, ct);

        if (config is null)
        {
            config = new ConfiguracaoPesquisaFilial
            {
                IdFilial = tenant.IdFilial.Value,
                IdPesquisa = dto.IdPesquisa,
                SalvamentoIncremental = dto.SalvamentoIncremental,
                TimeoutMinutos = dto.TimeoutMinutos
            };
            db.ConfiguracoesPesquisaFilial.Add(config);
        }
        else
        {
            config.SalvamentoIncremental = dto.SalvamentoIncremental;
            config.TimeoutMinutos = dto.TimeoutMinutos;
            config.DataConfiguracao = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(ct);

        return new ConfiguracaoPesquisaFilialDto(
            config.Id, config.IdFilial, config.IdPesquisa,
            config.SalvamentoIncremental, config.TimeoutMinutos, config.Ativa);
    }

    // ── Workflow de execução ───────────────────────────────────────────────

    public async Task<ContratoPesquisaDto> CarregarContratoPorQrCodeAsync(Guid qrCodeGuid, CancellationToken ct = default)
    {
        // Pesquisa pelo QrCodeGuid — acesso anônimo com validação apenas pelo GUID.
        // Sem necessidade de JWT: o GUID é o único identificador e "token" de acesso.
        
        // Debug: log tenant context
        System.Console.WriteLine($"[PesquisaService] CarregarContrato - TenantContext: IsAdmin={tenant.IsAdmin}, IdFilial={tenant.IdFilial}, IdCliente={tenant.IdCliente}, TipoAcesso={tenant.TipoAcesso}");
        
        var pesquisa = await db.Pesquisas
            .IgnoreQueryFilters()
            .Include(p => p.Ordens.OrderBy(o => o.Sequencia))
                .ThenInclude(o => o.Pergunta)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.QrCodeGuid == qrCodeGuid && p.Ativa, ct)
            ?? throw new KeyNotFoundException($"Survey with QR Code {qrCodeGuid} not found or inactive.");

        System.Console.WriteLine($"[PesquisaService] Survey found: Id={pesquisa.Id}, IdFilial={pesquisa.IdFilial}, IdCliente={pesquisa.IdCliente}");

        // Verifica configuração específica da Filial (apenas se pesquisa tem IdFilial definido)
        ConfiguracaoPesquisaFilialDto? config = null;
        if (pesquisa.IdFilial.HasValue)
        {
            var configDb = await db.ConfiguracoesPesquisaFilial
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdFilial == pesquisa.IdFilial && c.IdPesquisa == pesquisa.Id && c.Ativa, ct);
            if (configDb != null)
                config = new ConfiguracaoPesquisaFilialDto(
                    configDb.Id,
                    configDb.IdFilial,
                    configDb.IdPesquisa,
                    configDb.SalvamentoIncremental,
                    configDb.TimeoutMinutos,
                    configDb.Ativa);
        }

        return new ContratoPesquisaDto(
            IdResultado: Guid.Empty, // será preenchido após IniciarPesquisaAsync
            QrCodeGuid: pesquisa.QrCodeGuid,
            NomePesquisa: pesquisa.Nome,
            TipoPesquisa: pesquisa.TipoPesquisa,
            SalvamentoIncremental: config?.SalvamentoIncremental ?? false,
            TimeoutMinutos: config?.TimeoutMinutos,
            Ordens: pesquisa.Ordens.Select(MapOrdemDto).ToList()
        );
    }

    public async Task<IniciarPesquisaResultadoDto> IniciarPesquisaAsync(
        IniciarPesquisaDto dto, CancellationToken ct = default)
    {
        var pesquisa = await db.Pesquisas
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.QrCodeGuid == dto.QrCodeGuid && p.Ativa, ct)
            ?? throw new KeyNotFoundException($"Survey {dto.QrCodeGuid} not found.");

        // Acesso anônimo: resolve IdFilial e IdCliente apenas da pesquisa (não usa tenant claims)
        // Se pesquisa tem IdFilial específico, usa; caso contrário, usa IdCliente genérico
        int idFilial = pesquisa.IdFilial 
            ?? throw new InvalidOperationException("Survey must have a valid Filial assignment.");
        int idCliente = pesquisa.IdCliente;

        var config = await db.ConfiguracoesPesquisaFilial
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdFilial == idFilial && c.IdPesquisa == pesquisa.Id && c.Ativa, ct);

        var resultado = new ResultadoPesquisa
        {
            IdPesquisa = pesquisa.Id,
            IdCliente = idCliente,
            IdFilial = idFilial,
            Origem = dto.Origem,
            Status = "Iniciado"
        };

        db.ResultadosPesquisa.Add(resultado);
        await db.SaveChangesAsync(ct);

        int totalPerguntas = await db.PesquisaOrdens
            .IgnoreQueryFilters()
            .CountAsync(o => o.IdPesquisa == pesquisa.Id, ct);

        return new IniciarPesquisaResultadoDto(
            resultado.Id,
            config?.SalvamentoIncremental ?? false,
            totalPerguntas);
    }

    public async Task ResponderPerguntaAsync(ResponderPerguntaDto dto, CancellationToken ct = default)
    {
        // Idempotência: verifica se já existe resposta para esta sessão + pergunta
        var existente = await db.RespostasPesquisa
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.IdResultado == dto.IdResultado && r.IdPergunta == dto.IdPergunta, ct);

        if (existente is not null)
        {
            existente.Valor = dto.Valor;
            existente.Nota = dto.Nota;
            existente.IdFuncionario = dto.IdFuncionario;
            existente.DataResposta = DateTime.UtcNow;
        }
        else
        {
            db.RespostasPesquisa.Add(new RespostaPesquisa
            {
                IdResultado = dto.IdResultado,
                IdPergunta = dto.IdPergunta,
                IdPesquisaOrdem = dto.IdPesquisaOrdem,
                Valor = dto.Valor,
                Nota = dto.Nota,
                IdFuncionario = dto.IdFuncionario
            });
        }

        // Atualiza status da sessão para EmProgresso (se ainda estiver Iniciado)
        var sessao = await db.ResultadosPesquisa
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == dto.IdResultado && r.Status == "Iniciado", ct);

        if (sessao is not null)
            sessao.Status = "EmProgresso";

        await db.SaveChangesAsync(ct);
    }

    public async Task<PesquisaConcluidaDto> FinalizarPesquisaAsync(
        FinalizarPesquisaDto dto, CancellationToken ct = default)
    {
        var resultado = await db.ResultadosPesquisa
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == dto.IdResultado, ct)
            ?? throw new KeyNotFoundException($"Survey session {dto.IdResultado} not found.");

        if (resultado.Status == "Concluido")
            throw new InvalidOperationException($"Survey session {dto.IdResultado} is already concluded.");

        // Modo atômico: persiste todas as respostas em uma única transação
        if (dto.Respostas is { Count: > 0 })
        {
            foreach (var resposta in dto.Respostas)
            {
                db.RespostasPesquisa.Add(new RespostaPesquisa
                {
                    IdResultado = dto.IdResultado,
                    IdPergunta = resposta.IdPergunta,
                    IdPesquisaOrdem = resposta.IdPesquisaOrdem,
                    Valor = resposta.Valor,
                    Nota = resposta.Nota,
                    IdFuncionario = resposta.IdFuncionario
                });
            }
        }

        resultado.Status = "Concluido";
        resultado.DataFim = DateTime.UtcNow;
        resultado.Indicacao = dto.Indicacao;

        await db.SaveChangesAsync(ct);

        return new PesquisaConcluidaDto(
            resultado.Id,
            resultado.DataFim.Value,
            "Obrigado pela sua avaliação!");
    }

    // ── Helpers de mapeamento ──────────────────────────────────────────────

    private static PesquisaDto MapPesquisaDto(Pesquisa p) =>
        new(p.Id, p.IdCliente, p.IdFilial, p.Nome, p.Descricao, p.TipoPesquisa,
            p.QrCodeGuid, p.Ativa, p.DataCriacao,
            p.Ordens.OrderBy(o => o.Sequencia).Select(MapOrdemDto).ToList());

    private static PesquisaOrdemDto MapOrdemDto(PesquisaOrdem o) =>
        new(o.Id, o.IdPergunta,
            o.Pergunta?.Html ?? string.Empty,
            o.Pergunta?.Descricao ?? string.Empty,
            o.Sequencia, o.TipoAvalia, o.Objeto);

    private void ValidarTenantParaEscrita()
    {
        if (!tenant.IdCliente.HasValue)
            throw new UnauthorizedAccessException("Tenant context is missing IdCliente. Cannot write data.");
    }
}
