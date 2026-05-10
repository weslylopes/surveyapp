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
            .Include(p => p.Ordens)
                .ThenInclude(o => o.TipoStep)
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
            .Include(p => p.Ordens)
                .ThenInclude(o => o.TipoStep)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return pesquisa is null ? null : MapPesquisaDto(pesquisa);
    }

    public async Task<PesquisaDto> CriarPesquisaAsync(CriarPesquisaDto dto, CancellationToken ct = default)
    {
        ValidarTenantParaEscrita();

        var criadoPor = tenant.IsEmpresaScope ? "MATRIZ" : "FILIAL";

        var pesquisa = new Pesquisa
        {
            IdCliente = tenant.IdCliente!.Value,
            // MATRIZ cria Default (IdFilial nulo); FILIAL cria para sua própria filial
            IdFilial = tenant.IsEmpresaScope ? null : tenant.IdFilial,
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            TipoPesquisa = dto.TipoPesquisa,
            CriadoPor = criadoPor,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim
        };

        foreach (var ordemDto in dto.Ordens)
        {
            pesquisa.Ordens.Add(new PesquisaOrdem
            {
                IdPergunta = ordemDto.IdPergunta,
                Sequencia = ordemDto.Sequencia,
                IdTipoStep = ordemDto.IdTipoStep,
                IdSorteio = ordemDto.IdSorteio,
                Objeto = ordemDto.Objeto
            });
        }

        db.Pesquisas.Add(pesquisa);
        await db.SaveChangesAsync(ct);

        return MapPesquisaDto(pesquisa);
    }

    public async Task<WizardContextoDto> ObterContextoWizardAsync(CancellationToken ct = default)
    {
        var perguntas = await db.Perguntas
            .AsNoTracking()
            .Include(x => x.TipoStep)
            .OrderBy(x => x.Id)
            .Select(x => new WizardPerguntaDto(
                x.Id,
                x.Html,
                x.Descricao,
                x.IdTipoStep,
                x.TipoStep != null ? x.TipoStep.Codigo : string.Empty))
            .ToListAsync(ct);

        var pessoas = await db.Funcionarios
            .AsNoTracking()
            .Include(x => x.Tipo)
            .Where(x => !x.Deletado)
            .OrderBy(x => x.Nome)
            .Select(x => new WizardPessoaDto(
                x.Id,
                x.Nome,
                x.Sobrenome,
                x.IdTipo,
                x.Tipo != null ? x.Tipo.Nome : null))
            .ToListAsync(ct);

        var produtos = await db.Produtos
            .AsNoTracking()
            .Include(x => x.Tipo)
            .Where(x => !x.Deletado)
            .OrderBy(x => x.Nome)
            .Select(x => new WizardProdutoDto(
                x.Id,
                x.Nome,
                x.Descricao,
                x.IdTipo,
                x.Tipo != null ? x.Tipo.Nome : null))
            .ToListAsync(ct);

        var sorteios = await db.Sorteios
            .AsNoTracking()
            .OrderByDescending(x => x.DataCriacao)
            .Select(x => new WizardSorteioDto(
                x.Id,
                x.Titulo,
                x.Descricao,
                x.LabelCampo,
                x.TipoCampo,
                x.Ativo))
            .ToListAsync(ct);

        var tipoSteps = await db.TipoSteps
            .AsNoTracking()
            .Where(x => x.Ativo)
            .OrderBy(x => x.Ordem)
            .Select(x => new WizardTipoStepDto(
                x.Id,
                x.Codigo,
                x.Label,
                x.Descricao,
                x.Icone,
                x.RequereAvaliacao,
                x.RequereConfig,
                x.Ativo,
                x.Ordem))
            .ToListAsync(ct);

        return new WizardContextoDto(perguntas, pessoas, produtos, sorteios, tipoSteps);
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
                IdTipoStep = o.IdTipoStep,
                IdSorteio = o.IdSorteio,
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
        
        var hoje = DateTime.UtcNow;

        var pesquisa = await db.Pesquisas
            .IgnoreQueryFilters()
            .Include(p => p.Ordens.OrderBy(o => o.Sequencia))
                .ThenInclude(o => o.Pergunta)
            .Include(p => p.Ordens)
                .ThenInclude(o => o.TipoStep)
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.QrCodeGuid == qrCodeGuid
                && p.Ativa
                && (p.DataInicio == null || p.DataInicio <= hoje)
                && (p.DataFim == null || p.DataFim >= hoje), ct)
            ?? throw new KeyNotFoundException("Pesquisa nao encontrada ou fora do periodo de vigencia.");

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
        var hoje = DateTime.UtcNow;

        var pesquisa = await db.Pesquisas
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.QrCodeGuid == dto.QrCodeGuid
                && p.Ativa
                && (p.DataInicio == null || p.DataInicio <= hoje)
                && (p.DataFim == null || p.DataFim >= hoje), ct)
            ?? throw new KeyNotFoundException("Pesquisa nao encontrada ou fora do periodo de vigencia.");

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
            existente.IdPessoa = dto.IdPessoa;
            existente.IdProduto = dto.IdProduto;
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
                IdPessoa = dto.IdPessoa,
                IdProduto = dto.IdProduto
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
                    IdPessoa = resposta.IdPessoa,
                    IdProduto = resposta.IdProduto
                });

                if (!string.IsNullOrWhiteSpace(resposta.NumeroContribuinte))
                {
                    var ordem = await db.PesquisaOrdens
                        .IgnoreQueryFilters()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == resposta.IdPesquisaOrdem && x.IdPesquisa == resultado.IdPesquisa, ct);

                    if (ordem?.IdSorteio is int idSorteio)
                    {
                        db.ParticipantesSorteio.Add(new ParticipanteSorteio
                        {
                            IdSorteio = idSorteio,
                            IdPesquisa = resultado.IdPesquisa,
                            IdFilial = resultado.IdFilial,
                            IdResultado = resultado.Id,
                            NumeroContribuinte = resposta.NumeroContribuinte,
                            DataParticipacao = DateTime.UtcNow
                        });
                    }
                }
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
            p.QrCodeGuid, p.CriadoPor, p.Ativa, p.DataCriacao, p.DataInicio, p.DataFim,
            p.Ordens.OrderBy(o => o.Sequencia).Select(MapOrdemDto).ToList());

    private static PesquisaOrdemDto MapOrdemDto(PesquisaOrdem o) =>
        new(o.Id, o.IdPergunta,
            o.Pergunta?.Html ?? string.Empty,
            o.Pergunta?.Descricao ?? string.Empty,
            o.Sequencia,
            o.IdTipoStep,
            o.TipoStep?.Codigo ?? string.Empty,
            o.TipoStep?.RequereAvaliacao ?? false,
            o.IdSorteio,
            o.Objeto);

    private void ValidarTenantParaEscrita()
    {
        if (!tenant.IdCliente.HasValue)
            throw new UnauthorizedAccessException("Tenant context is missing IdCliente. Cannot write data.");
    }
}
