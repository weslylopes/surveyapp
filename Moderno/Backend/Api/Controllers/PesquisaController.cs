using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;

namespace Api.Controllers;

/// <summary>
/// Endpoints de ciclo de vida de Pesquisas:
/// - Gestão de templates (perfis MATRIZ/FILIAL)
/// - Execução passo a passo ou atômica (perfil AVALIACAO via QR Code)
/// </summary>
[ApiController]
[Route("api/pesquisas")]
public class PesquisaController(IPesquisaApplicationService service) : ControllerBase
{
    // ── Gerenciamento de templates (requer perfil de backoffice) ──────────

    /// <summary>Lista pesquisas visíveis ao tenant atual.</summary>
    [HttpGet]
    [Authorize(Policy = "Backoffice")]
    public async Task<ActionResult<IReadOnlyList<PesquisaDto>>> Listar(CancellationToken ct)
    {
        var resultado = await service.ListarPesquisasAsync(ct);
        return Ok(resultado);
    }

    /// <summary>Obtém detalhes e sequência de perguntas de uma pesquisa.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "Backoffice")]
    public async Task<ActionResult<PesquisaDto>> Obter(Guid id, CancellationToken ct)
    {
        var resultado = await service.ObterPesquisaPorIdAsync(id, ct);
        return resultado is null ? NotFound() : Ok(resultado);
    }

    [HttpGet("wizard/contexto")]
    [Authorize(Policy = "Backoffice")]
    public async Task<ActionResult<WizardContextoDto>> ObterContextoWizard(CancellationToken ct)
    {
        var contexto = await service.ObterContextoWizardAsync(ct);
        return Ok(contexto);
    }

    /// <summary>
    /// Cria um template de pesquisa.
    /// MATRIZ: cria como Default da Empresa (herdada por todas as Filiais).
    /// FILIAL: cria pesquisa própria da Filial.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Backoffice")]
    public async Task<ActionResult<PesquisaDto>> Criar([FromBody] CriarPesquisaDto dto, CancellationToken ct)
    {
        var resultado = await service.CriarPesquisaAsync(dto, ct);
        return CreatedAtAction(nameof(Obter), new { id = resultado.Id }, resultado);
    }

    /// <summary>Atualiza a sequência/tipo de perguntas de uma pesquisa.</summary>
    [HttpPut("{id:guid}/ordens")]
    [Authorize(Policy = "Backoffice")]
    public async Task<ActionResult<PesquisaDto>> AtualizarOrdens(
        Guid id, [FromBody] IReadOnlyList<CriarPesquisaOrdemDto> ordens, CancellationToken ct)
    {
        try
        {
            var resultado = await service.AtualizarOrdensPesquisaAsync(id, ordens, ct);
            return Ok(resultado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>Desativa uma pesquisa (soft delete).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Backoffice")]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken ct)
    {
        var removido = await service.DesativarPesquisaAsync(id, ct);
        return removido ? NoContent() : NotFound();
    }

    // ── Configuração por Filial ────────────────────────────────────────────

    /// <summary>
    /// Salva a configuração de execução de uma pesquisa para a Filial atual.
    /// Define se o salvamento será incremental (passo a passo) ou atômico (bulk).
    /// </summary>
    [HttpPost("configuracao-filial")]
    [Authorize(Policy = "Backoffice")]
    public async Task<ActionResult<ConfiguracaoPesquisaFilialDto>> SalvarConfiguracaoFilial(
        [FromBody] SalvarConfiguracaoFilialDto dto, CancellationToken ct)
    {
        try
        {
            var resultado = await service.SalvarConfiguracaoFilialAsync(dto, ct);
            return Ok(resultado);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    // ── Workflow de execução pelo participante (QR Code / AVALIACAO) ──────

    /// <summary>
    /// Carrega o contrato completo da pesquisa a partir do GUID do QR Code.
    /// Acesso anônimo: validação apenas pelo GUID.
    /// </summary>
    [HttpGet("contrato/{qrCodeGuid:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ContratoPesquisaDto>> CarregarContrato(Guid qrCodeGuid, CancellationToken ct)
    {
        try
        {
            var contrato = await service.CarregarContratoPorQrCodeAsync(qrCodeGuid, ct);
            return Ok(contrato);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    /// <summary>
    /// Inicia uma sessão de pesquisa e retorna o ID (GUID) da sessão.
    /// Acesso anônimo: validação apenas pelo GUID da pesquisa.
    /// </summary>
    [HttpPost("iniciar")]
    [AllowAnonymous]
    public async Task<ActionResult<IniciarPesquisaResultadoDto>> Iniciar(
        [FromBody] IniciarPesquisaDto dto, CancellationToken ct)
    {
        try
        {
            var resultado = await service.IniciarPesquisaAsync(dto, ct);
            return Ok(resultado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Salva a resposta de uma pergunta individual (modo incremental, passo a passo).
    /// Acesso anônimo com GUID: valida propriedade da sessão via GUID da pesquisa e resultado.
    /// </summary>
    [HttpPost("responder")]
    [AllowAnonymous]
    public async Task<IActionResult> Responder([FromBody] ResponderPerguntaDto dto, CancellationToken ct)
    {
        await service.ResponderPerguntaAsync(dto, ct);
        return NoContent();
    }

    /// <summary>
    /// Finaliza a sessão de pesquisa.
    /// Acesso anônimo com GUID: valida propriedade da sessão via GUID.
    /// </summary>
    [HttpPost("finalizar")]
    [AllowAnonymous]
    public async Task<ActionResult<PesquisaConcluidaDto>> Finalizar(
        [FromBody] FinalizarPesquisaDto dto, CancellationToken ct)
    {
        try
        {
            var resultado = await service.FinalizarPesquisaAsync(dto, ct);
            return Ok(resultado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
