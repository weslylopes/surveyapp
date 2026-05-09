using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Entities;

namespace Api.Controllers;

[ApiController]
[Authorize(Policy = "Avaliacao")]
[Route("api/[controller]")]
public class SurveyController(ISurveyApplicationService service) : ControllerBase
{
    [HttpGet("filiais/{idFilial:int}/ordens")]
    public async Task<ActionResult<List<Ordem>>> ObterOrdensFilialAsync(int idFilial, CancellationToken cancellationToken)
        => Ok(await service.ObterOrdensFilialAsync(idFilial, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/funcionarios/selecao")]
    public async Task<ActionResult<FuncionarioSelectionResultDto>> ObterFuncionariosParaSelecaoAsync(
        int idFilial,
        [FromQuery] string objetoOrdem,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(objetoOrdem))
        {
            return BadRequest("O parametro objetoOrdem e obrigatorio.");
        }

        var result = await service.ObterFuncionariosParaSelecaoAsync(idFilial, objetoOrdem, cancellationToken);
        return Ok(result);
    }

    [HttpPost("respostas")]
    public async Task<ActionResult> GravarRespostasAsync([FromBody] SubmitSurveyAnswersRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await service.GravarRespostasAsync(request.Respostas, request.Indicacao, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("rotas/resolver")]
    public ActionResult<string> ResolverRotaPorOrdem([FromBody] Ordem ordem)
    {
        var rota = service.ResolverRotaPorOrdem(ordem);
        return Ok(rota);
    }

    public sealed record SubmitSurveyAnswersRequest(List<SurveyAnswerDto> Respostas, string Indicacao);
}
