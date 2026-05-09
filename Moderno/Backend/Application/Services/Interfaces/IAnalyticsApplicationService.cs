using Moderno.Backend.Application.DTOs;

namespace Moderno.Backend.Application.Services.Interfaces;

public interface IAnalyticsApplicationService
{
    Task<List<FuncionarioHumorSummaryDto>> ObterHumorPorFuncionarioAsync(int idFilial, int ano, string objeto, CancellationToken cancellationToken = default);
    Task<List<ChartExDto>> ObterMediaMensalEstrelasAsync(int idFilial, int ano, string tipoObjeto, CancellationToken cancellationToken = default);
    Task<IndicacaoResumoDto?> ObterIndicacaoPorFuncionarioAsync(int idFilial, int idFuncionario, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default);
    Task<FuncionarioHumorPeriodoDto?> ObterHumorPorFuncionarioPeriodoAsync(int idFilial, int idFuncionario, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default);
    Task<ChartExDto> ObterMediaEstrelaFuncionarioPeriodoAsync(int idFilial, int idFuncionario, string tipoObjeto, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default);
    Task<List<IndicacaoRelacionadaDto>> ObterIndicacaoRelacionadosPorFuncionarioAsync(int idFilial, int idFuncionario, DateTime dataInicial, DateTime dataFinal, CancellationToken cancellationToken = default);
    Task<FilialIndicacaoMensalDto> ObterIndicacaoFilialMensalAsync(int idFilial, int ano, CancellationToken cancellationToken = default);
    Task<FilialHumorResumoDto> ObterResumoHumorFilialAnoAsync(int idFilial, int ano, CancellationToken cancellationToken = default);
    Task<List<FilialDashboardDto>> ObterDashboardMatrizAsync(int idCliente, int ano, CancellationToken cancellationToken = default);
}
