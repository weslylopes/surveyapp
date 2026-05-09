using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Persistence;
using System.Globalization;

namespace Moderno.Backend.Application.Services;

public class AnalyticsApplicationService(AppDbContext context) : IAnalyticsApplicationService
{
    public async Task<List<FuncionarioHumorSummaryDto>> ObterHumorPorFuncionarioAsync(int idFilial, int ano, string objeto, CancellationToken cancellationToken = default)
    {
        var query = context.Principais
            .AsNoTracking()
            .Where(x =>
                x.IdFilial == idFilial &&
                x.Data.Year == ano &&
                x.TipoPesquisa == "Humor" &&
                (objeto == "Todos" || x.Objeto == objeto));

        var baseList = await query
            .GroupBy(x => new { x.IdObjeto, x.Nota })
            .Select(g => new { g.Key.IdObjeto, Nota = g.Key.Nota ?? "0", Soma = g.Count() })
            .ToListAsync(cancellationToken);

        var ids = baseList.Select(x => x.IdObjeto).Distinct().ToList();
        var funcionarios = await context.Funcionarios
            .AsNoTracking()
            .Where(x => ids.Contains(x.IdFuncionario))
            .ToDictionaryAsync(x => x.IdFuncionario, cancellationToken);

        var mediasEstrela = await context.Principais
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && x.Data.Year == ano && x.TipoPesquisa == "Estrela")
            .GroupBy(x => x.IdObjeto)
            .Select(g => new { IdObjeto = g.Key, Media = g.Average(x => Convert.ToDecimal(x.Nota)) })
            .ToDictionaryAsync(x => x.IdObjeto, x => x.Media, cancellationToken);

        var result = new List<FuncionarioHumorSummaryDto>();
        foreach (var id in ids)
        {
            var grupo = baseList.Where(x => x.IdObjeto == id).ToList();
            var total = grupo.Sum(x => x.Soma);
            if (!funcionarios.TryGetValue(id, out var func) || total == 0) continue;

            decimal pct1 = GetPercent(grupo.Select(x => (x.Nota, x.Soma)).ToList(), "1", total);
            decimal pct2 = GetPercent(grupo.Select(x => (x.Nota, x.Soma)).ToList(), "2", total);
            decimal pct3 = GetPercent(grupo.Select(x => (x.Nota, x.Soma)).ToList(), "3", total);
            decimal pct4 = GetPercent(grupo.Select(x => (x.Nota, x.Soma)).ToList(), "4", total);
            var media = mediasEstrela.TryGetValue(id, out var m) ? m : 0;
            var estrelaWidth = Convert.ToInt32(media * 10) * 2;

            result.Add(new FuncionarioHumorSummaryDto(
                id,
                $"{func.Nome} ({func.Funcao})",
                func.Foto,
                total > 1 ? $"{total} Avaliações!" : $"{total} Avaliação!",
                new ProgressBarDto($"width: {pct1}%", $"{pct1}%"),
                new ProgressBarDto($"width: {pct2}%", $"{pct2}%"),
                new ProgressBarDto($"width: {pct3}%", $"{pct3}%"),
                new ProgressBarDto($"width: {pct4}%", $"{pct4}%"),
                new ProgressBarDto($"width: {estrelaWidth}%", $"{media:0.0}/Média")));
        }

        return result;
    }

    public async Task<List<ChartExDto>> ObterMediaMensalEstrelasAsync(int idFilial, int ano, string tipoObjeto, CancellationToken cancellationToken = default)
    {
        var data = await context.Principais
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && x.Data.Year == ano && x.TipoPesquisa == "Estrela" && (tipoObjeto == "Todos" || x.Objeto == tipoObjeto))
            .GroupBy(x => new { x.IdObjeto, Mes = x.Data.Month })
            .Select(g => new { g.Key.IdObjeto, g.Key.Mes, Media = g.Average(x => Convert.ToDecimal(x.Nota)) })
            .ToListAsync(cancellationToken);

        var ids = data.Select(x => x.IdObjeto).Distinct().ToList();
        var funcionarios = await context.Funcionarios
            .AsNoTracking()
            .Where(x => ids.Contains(x.IdFuncionario))
            .ToDictionaryAsync(x => x.IdFuncionario, cancellationToken);

        var result = new List<ChartExDto>();
        foreach (var id in ids)
        {
            if (!funcionarios.TryGetValue(id, out var func)) continue;

            var serie = Enumerable.Repeat(0m, 12).ToList();
            foreach (var ponto in data.Where(x => x.IdObjeto == id))
            {
                serie[ponto.Mes - 1] = ponto.Media;
            }

            result.Add(new ChartExDto($"*{func.Nome}*", serie, null));
        }

        return result;
    }

    public async Task<IndicacaoResumoDto?> ObterIndicacaoPorFuncionarioAsync(int idFilial, int idFuncionario, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default)
    {
        var query = await context.Principais
            .AsNoTracking()
            .Where(x =>
                x.IdFilial == idFilial &&
                x.IdObjeto == idFuncionario &&
                x.TipoPesquisa == "SimNao" &&
                x.Data >= dataInicial &&
                x.Data <= dataFinal)
            .ToListAsync(cancellationToken);

        if (query.Count == 0) return null;

        var positivo = query.Count(x => x.Nota == "2");
        var negativo = query.Count(x => x.Nota == "1");
        var func = await context.Funcionarios.AsNoTracking().FirstOrDefaultAsync(x => x.IdFuncionario == idFuncionario, cancellationToken);

        return new IndicacaoResumoDto(idFuncionario, positivo, negativo, func?.Nome);
    }

    public async Task<FuncionarioHumorPeriodoDto?> ObterHumorPorFuncionarioPeriodoAsync(int idFilial, int idFuncionario, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default)
    {
        var query = await context.Principais
            .AsNoTracking()
            .Where(x =>
                x.IdFilial == idFilial &&
                x.IdObjeto == idFuncionario &&
                x.TipoPesquisa == "Humor" &&
                x.Data >= dataInicial &&
                x.Data <= dataFinal)
            .GroupBy(x => x.Nota ?? "0")
            .Select(g => new { Nota = g.Key, Soma = g.Count() })
            .ToListAsync(cancellationToken);

        var total = query.Sum(x => x.Soma);
        if (total == 0)
        {
            return null;
        }

        var funcionario = await context.Funcionarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdFuncionario == idFuncionario, cancellationToken);

        var pct1 = GetPercent(query.Select(x => (x.Nota, x.Soma)).ToList(), "1", total);
        var pct2 = GetPercent(query.Select(x => (x.Nota, x.Soma)).ToList(), "2", total);
        var pct3 = GetPercent(query.Select(x => (x.Nota, x.Soma)).ToList(), "3", total);
        var pct4 = GetPercent(query.Select(x => (x.Nota, x.Soma)).ToList(), "4", total);

        return new FuncionarioHumorPeriodoDto(
            idFuncionario,
            funcionario?.Nome,
            funcionario?.Foto,
            total > 1 ? $"{total} Avaliações!" : $"{total} Avaliação!",
            new ProgressBarDto($"width: {pct1}%", $"{pct1}%"),
            new ProgressBarDto($"width: {pct2}%", $"{pct2}%"),
            new ProgressBarDto($"width: {pct3}%", $"{pct3}%"),
            new ProgressBarDto($"width: {pct4}%", $"{pct4}%"));
    }

    public async Task<ChartExDto> ObterMediaEstrelaFuncionarioPeriodoAsync(int idFilial, int idFuncionario, string tipoObjeto, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default)
    {
        var funcionario = await context.Funcionarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdFuncionario == idFuncionario, cancellationToken);

        var itens = await context.Principais
            .AsNoTracking()
            .Where(x =>
                x.IdFilial == idFilial &&
                x.IdObjeto == idFuncionario &&
                x.TipoPesquisa == "Estrela" &&
                x.Data >= dataInicial &&
                x.Data <= dataFinal &&
                (tipoObjeto == "Todos" || x.Objeto == tipoObjeto))
            .GroupBy(x => x.Data.Month)
            .Select(g => new
            {
                Mes = g.Key,
                Media = g.Average(x => ParseNotaDecimal(x.Nota))
            })
            .OrderBy(x => x.Mes)
            .ToListAsync(cancellationToken);

        var meses = new List<string>();
        var dados = new List<decimal>();
        foreach (var item in itens)
        {
            meses.Add(MonthLabel(item.Mes));
            dados.Add(item.Media);
        }

        return new ChartExDto(funcionario?.Nome ?? string.Empty, dados, meses);
    }

    public async Task<List<IndicacaoRelacionadaDto>> ObterIndicacaoRelacionadosPorFuncionarioAsync(int idFilial, int idFuncionario, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default)
    {
        var funcionarioBase = await context.Funcionarios
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdFuncionario == idFuncionario, cancellationToken);

        if (funcionarioBase is null)
        {
            return [];
        }

        var agregados = await context.Principais
            .AsNoTracking()
            .Where(x =>
                x.IdFilial == idFilial &&
                x.TipoPesquisa == "SimNao" &&
                x.Data >= dataInicial &&
                x.Data <= dataFinal)
            .GroupBy(x => x.IdObjeto)
            .Select(g => new
            {
                IdFuncionario = g.Key,
                Positivo = g.Count(x => x.Nota == "2"),
                Negativo = g.Count(x => x.Nota == "1")
            })
            .ToListAsync(cancellationToken);

        var ids = agregados.Select(x => x.IdFuncionario).ToList();
        var funcionarios = await context.Funcionarios
            .AsNoTracking()
            .Where(x => ids.Contains(x.IdFuncionario) && x.Funcao == funcionarioBase.Funcao)
            .ToDictionaryAsync(x => x.IdFuncionario, cancellationToken);

        var result = new List<IndicacaoRelacionadaDto>();
        foreach (var item in agregados)
        {
            if (!funcionarios.TryGetValue(item.IdFuncionario, out var func))
            {
                continue;
            }

            var total = item.Positivo + item.Negativo;
            result.Add(new IndicacaoRelacionadaDto(
                func.IdFuncionario,
                func.Nome,
                func.Foto,
                func.Profissao,
                item.Positivo,
                item.Negativo,
                total));
        }

        return result;
    }

    public async Task<FilialIndicacaoMensalDto> ObterIndicacaoFilialMensalAsync(int idFilial, int ano, CancellationToken cancellationToken = default)
    {
        var itens = await context.Principais
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && x.Data.Year == ano && x.TipoPesquisa == "SimNao")
            .GroupBy(x => x.Data.Month)
            .Select(g => new
            {
                Mes = g.Key,
                Positivo = g.Count(x => x.Nota == "2"),
                Negativo = g.Count(x => x.Nota == "1")
            })
            .ToListAsync(cancellationToken);

        var positivos = Enumerable.Repeat(0m, 12).ToList();
        var negativos = Enumerable.Repeat(0m, 12).ToList();
        foreach (var item in itens)
        {
            positivos[item.Mes - 1] = item.Positivo;
            negativos[item.Mes - 1] = item.Negativo;
        }

        return new FilialIndicacaoMensalDto(positivos, negativos);
    }

    public async Task<FilialHumorResumoDto> ObterResumoHumorFilialAnoAsync(int idFilial, int ano, CancellationToken cancellationToken = default)
    {
        var humor = await context.Principais
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && x.Data.Year == ano && x.TipoPesquisa == "Humor")
            .GroupBy(x => x.Nota ?? "0")
            .Select(g => new { Nota = g.Key, Soma = g.Count() })
            .ToListAsync(cancellationToken);

        var totalHumor = humor.Sum(x => x.Soma);
        var pessimo = GetPercent(humor.Select(x => (x.Nota, x.Soma)).ToList(), "1", totalHumor);
        var mau = GetPercent(humor.Select(x => (x.Nota, x.Soma)).ToList(), "2", totalHumor);
        var bom = GetPercent(humor.Select(x => (x.Nota, x.Soma)).ToList(), "3", totalHumor);
        var otimo = GetPercent(humor.Select(x => (x.Nota, x.Soma)).ToList(), "4", totalHumor);

        var mediaEstrela = await context.Principais
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && x.Data.Year == ano && x.TipoPesquisa == "Estrela")
            .Select(x => ParseNotaDecimal(x.Nota))
            .DefaultIfEmpty(0)
            .AverageAsync(cancellationToken);

        var estrelaWidth = Convert.ToInt32(mediaEstrela * 10) * 2;
        return new FilialHumorResumoDto(idFilial, pessimo, mau, bom, otimo, estrelaWidth, mediaEstrela);
    }

    public async Task<List<FilialDashboardDto>> ObterDashboardMatrizAsync(int idCliente, int ano, CancellationToken cancellationToken = default)
    {
        var filiais = await context.Filiais
            .AsNoTracking()
            .Where(x => x.IdCliente == idCliente)
            .ToDictionaryAsync(x => x.IdFilial, cancellationToken);

        var principais = await context.Principais
            .AsNoTracking()
            .Where(x => x.IdCliente == idCliente && x.Data.Year == ano)
            .ToListAsync(cancellationToken);

        var result = new List<FilialDashboardDto>();
        foreach (var filial in filiais)
        {
            var itens = principais.Where(x => x.IdFilial == filial.Key).ToList();

            var humor = itens
                .Where(x => x.TipoPesquisa == "Humor")
                .GroupBy(x => x.Nota ?? "0")
                .Select(g => (Nota: g.Key, Soma: g.Count()))
                .ToList();

            var totalHumor = humor.Sum(x => x.Soma);
            var pessimo = GetPercent(humor, "1", totalHumor);
            var mau = GetPercent(humor, "2", totalHumor);
            var bom = GetPercent(humor, "3", totalHumor);
            var otimo = GetPercent(humor, "4", totalHumor);

            var estrelas = itens.Where(x => x.TipoPesquisa == "Estrela").Select(x => ParseNotaDecimal(x.Nota)).ToList();
            var mediaEstrela = estrelas.Count == 0 ? 0 : estrelas.Average();
            var estrelaWidth = Convert.ToInt32(mediaEstrela * 10) * 2;

            var positivo = itens.Count(x => x.TipoPesquisa == "SimNao" && x.Nota == "2");
            var negativo = itens.Count(x => x.TipoPesquisa == "SimNao" && x.Nota == "1");
            var totalIndic = positivo + negativo;

            var pctPos = totalIndic == 0 ? 0 : decimal.Round(positivo * 100m / totalIndic, 0);
            var pctNeg = totalIndic == 0 ? 0 : decimal.Round(negativo * 100m / totalIndic, 0);

            result.Add(new FilialDashboardDto(
                filial.Key,
                filial.Value.NomeFantasia,
                pessimo,
                mau,
                bom,
                otimo,
                estrelaWidth,
                mediaEstrela,
                positivo,
                negativo,
                pctPos,
                pctNeg));
        }

        return result.OrderBy(x => x.NomeFilial).ToList();
    }

    private static decimal GetPercent(IEnumerable<(string Nota, int Soma)> grupo, string nota, int total)
    {
        var valor = grupo.Where(x => x.Nota == nota).Select(x => x.Soma).FirstOrDefault();
        if (valor == 0 || total == 0) return 0;
        return decimal.Round(valor * 100m / total, 0);
    }

    private static decimal ParseNotaDecimal(string? nota)
    {
        if (string.IsNullOrWhiteSpace(nota))
        {
            return 0;
        }

        if (decimal.TryParse(nota, NumberStyles.Number, CultureInfo.InvariantCulture, out var valorInvariant))
        {
            return valorInvariant;
        }

        if (decimal.TryParse(nota, NumberStyles.Number, CultureInfo.GetCultureInfo("pt-BR"), out var valorPtBr))
        {
            return valorPtBr;
        }

        return 0;
    }

    private static string MonthLabel(int mes)
        => mes switch
        {
            1 => "Jan",
            2 => "Fev",
            3 => "Mar",
            4 => "Abr",
            5 => "Mai",
            6 => "Jun",
            7 => "Jul",
            8 => "Ago",
            9 => "Set",
            10 => "Out",
            11 => "Nov",
            12 => "Dez",
            _ => mes.ToString(CultureInfo.InvariantCulture)
        };
}
