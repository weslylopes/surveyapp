using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;

namespace Api.Controllers;

[ApiController]
[Authorize(Policy = "Backoffice")]
[Route("api/[controller]")]
public class AnalyticsController(IAnalyticsApplicationService service) : ControllerBase
{
    [HttpGet("filiais/{idFilial:int}/humor-funcionarios")]
    public async Task<ActionResult<List<FuncionarioHumorSummaryDto>>> ObterHumorPorFuncionarioAsync(
        int idFilial,
        [FromQuery] int ano,
        [FromQuery] string objeto = "Todos",
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterHumorPorFuncionarioAsync(idFilial, ano, objeto, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/estrelas-mensal")]
    public async Task<ActionResult<List<ChartExDto>>> ObterMediaMensalEstrelasAsync(
        int idFilial,
        [FromQuery] int ano,
        [FromQuery] string tipoObjeto = "Todos",
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterMediaMensalEstrelasAsync(idFilial, ano, tipoObjeto, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/funcionarios/{idFuncionario:int}/indicacao")]
    public async Task<ActionResult<IndicacaoResumoDto?>> ObterIndicacaoPorFuncionarioAsync(
        int idFilial,
        int idFuncionario,
        [FromQuery] DateTime dataInicial,
        [FromQuery] DateTime dataFinal,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterIndicacaoPorFuncionarioAsync(idFilial, idFuncionario, dataInicial, dataFinal, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/funcionarios/{idFuncionario:int}/humor-periodo")]
    public async Task<ActionResult<FuncionarioHumorPeriodoDto?>> ObterHumorPorFuncionarioPeriodoAsync(
        int idFilial,
        int idFuncionario,
        [FromQuery] DateTime dataInicial,
        [FromQuery] DateTime dataFinal,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterHumorPorFuncionarioPeriodoAsync(idFilial, idFuncionario, dataInicial, dataFinal, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/funcionarios/{idFuncionario:int}/estrela-periodo")]
    public async Task<ActionResult<ChartExDto>> ObterMediaEstrelaFuncionarioPeriodoAsync(
        int idFilial,
        int idFuncionario,
        [FromQuery] string tipoObjeto,
        [FromQuery] DateTime dataInicial,
        [FromQuery] DateTime dataFinal,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterMediaEstrelaFuncionarioPeriodoAsync(idFilial, idFuncionario, tipoObjeto, dataInicial, dataFinal, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/funcionarios/{idFuncionario:int}/indicacao-relacionados")]
    public async Task<ActionResult<List<IndicacaoRelacionadaDto>>> ObterIndicacaoRelacionadosPorFuncionarioAsync(
        int idFilial,
        int idFuncionario,
        [FromQuery] DateTime dataInicial,
        [FromQuery] DateTime dataFinal,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterIndicacaoRelacionadosPorFuncionarioAsync(idFilial, idFuncionario, dataInicial, dataFinal, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/indicacao-mensal")]
    public async Task<ActionResult<FilialIndicacaoMensalDto>> ObterIndicacaoFilialMensalAsync(
        int idFilial,
        [FromQuery] int ano,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterIndicacaoFilialMensalAsync(idFilial, ano, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/resumo-humor")]
    public async Task<ActionResult<FilialHumorResumoDto>> ObterResumoHumorFilialAnoAsync(
        int idFilial,
        [FromQuery] int ano,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterResumoHumorFilialAnoAsync(idFilial, ano, cancellationToken));

    [HttpGet("clientes/{idCliente:int}/dashboard")]
    public async Task<ActionResult<List<FilialDashboardDto>>> ObterDashboardMatrizAsync(
        int idCliente,
        [FromQuery] int ano,
        CancellationToken cancellationToken = default)
        => Ok(await service.ObterDashboardMatrizAsync(idCliente, ano, cancellationToken));
}
