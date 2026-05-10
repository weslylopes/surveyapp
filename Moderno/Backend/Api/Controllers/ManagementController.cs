using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Entities;

namespace Api.Controllers;

[ApiController]
[Authorize(Policy = "Backoffice")]
[Route("api/[controller]")]
public class ManagementController(IManagementApplicationService service) : ControllerBase
{
    [HttpGet("clientes")]
    public async Task<ActionResult<List<ClienteDto>>> ListarClientesAsync(CancellationToken cancellationToken)
        => Ok(await service.ListarClientesAsync(cancellationToken));

    [HttpGet("clientes/{idCliente:int}")]
    public async Task<ActionResult<ClienteDto>> ObterClientePorIdAsync(int idCliente, CancellationToken cancellationToken)
    {
        var item = await service.ObterClientePorIdAsync(idCliente, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("clientes")]
    public async Task<ActionResult<int>> CriarClienteAsync([FromBody] ClienteUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertClienteAsync(dto with { IdCliente = 0 }, cancellationToken);
            return CreatedAtAction(nameof(ObterClientePorIdAsync), new { idCliente = id }, id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("clientes/{idCliente:int}")]
    public async Task<ActionResult<int>> AtualizarClienteAsync(int idCliente, [FromBody] ClienteUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertClienteAsync(dto with { IdCliente = idCliente }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("clientes/{idCliente:int}/filiais")]
    public async Task<ActionResult<List<FilialDto>>> ListarFiliaisClienteAsync(int idCliente, CancellationToken cancellationToken)
        => Ok(await service.ListarFiliaisPorClienteAsync(idCliente, cancellationToken));

    [HttpGet("filiais/{idFilial:int}")]
    public async Task<ActionResult<FilialDto>> ObterFilialPorIdAsync(int idFilial, CancellationToken cancellationToken)
    {
        var item = await service.ObterFilialPorIdAsync(idFilial, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("filiais")]
    public async Task<ActionResult<int>> CriarFilialAsync([FromBody] FilialUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertFilialAsync(dto with { IdFilial = 0 }, cancellationToken);
            return CreatedAtAction(nameof(ObterFilialPorIdAsync), new { idFilial = id }, id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("filiais/{idFilial:int}")]
    public async Task<ActionResult<int>> AtualizarFilialAsync(int idFilial, [FromBody] FilialUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertFilialAsync(dto with { IdFilial = idFilial }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("filiais/{idFilial:int}/mobile-config")]
    public async Task<ActionResult> AtualizarConfiguracaoMobileFilialAsync(int idFilial, [FromBody] FilialMobileConfigDto dto, CancellationToken cancellationToken)
    {
        try
        {
            await service.AtualizarConfiguracaoMobileFilialAsync(dto with { IdFilial = idFilial }, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("pessoas/{idPessoa:int}")]
    public async Task<ActionResult<PessoaDto>> ObterPessoaPorIdAsync(int idPessoa, CancellationToken cancellationToken)
    {
        var item = await service.ObterPessoaPorIdAsync(idPessoa, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("filiais/{idFilial:int}/pessoas")]
    public async Task<ActionResult<List<PessoaDto>>> ListarPessoasAsync(
        int idFilial,
        [FromQuery] string? nome,
        [FromQuery] bool apenasTurno,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(nome))
        {
            return Ok(await service.BuscarPessoasPorNomeAsync(idFilial, nome, cancellationToken));
        }

        if (apenasTurno)
        {
            var turno = await service.ListarFuncionariosFilialHoraAsync(idFilial, cancellationToken);
            return Ok(turno.Select(MapPessoaDto).ToList());
        }

        return Ok(await service.BuscarPessoasPorNomeAsync(idFilial, null, cancellationToken));
    }

    [HttpPost("pessoas")]
    public async Task<ActionResult<int>> CriarPessoaAsync([FromBody] PessoaUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertPessoaAsync(dto with { IdPessoa = 0 }, cancellationToken);
            return CreatedAtAction(nameof(ObterPessoaPorIdAsync), new { idPessoa = id }, id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("pessoas/{idPessoa:int}")]
    public async Task<ActionResult<int>> AtualizarPessoaAsync(int idPessoa, [FromBody] PessoaUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertPessoaAsync(dto with { IdPessoa = idPessoa }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("pessoas/{idPessoa:int}")]
    public async Task<ActionResult> InativarPessoaAsync(int idPessoa, CancellationToken cancellationToken)
    {
        try
        {
            await service.InativarPessoaAsync(idPessoa, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("filiais/{idFilial:int}/tipos")]
    public async Task<ActionResult<List<TipoDto>>> ListarTiposFilialAsync(
        int idFilial,
        [FromQuery] string? contexto,
        [FromQuery] bool somenteAtivas = true,
        CancellationToken cancellationToken = default)
        => Ok(await service.ListarTiposFilialAsync(idFilial, contexto, somenteAtivas, cancellationToken));

    [HttpPost("tipos")]
    public async Task<ActionResult<int>> CriarTipoAsync([FromBody] TipoUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertTipoAsync(dto with { IdTipo = 0 }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("tipos/{idTipo:int}")]
    public async Task<ActionResult<int>> AtualizarTipoAsync(int idTipo, [FromBody] TipoUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertTipoAsync(dto with { IdTipo = idTipo }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("tipos/{idTipo:int}")]
    public async Task<ActionResult> InativarTipoAsync(int idTipo, CancellationToken cancellationToken)
    {
        try
        {
            await service.InativarTipoAsync(idTipo, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("filiais/{idFilial:int}/sorteios")]
    public async Task<ActionResult<List<SorteioDto>>> ListarSorteiosFilialAsync(int idFilial, CancellationToken cancellationToken)
        => Ok(await service.ListarSorteiosAsync(idFilial, cancellationToken));

    [HttpGet("sorteios/{idSorteio:int}")]
    public async Task<ActionResult<SorteioDto>> ObterSorteioPorIdAsync(int idSorteio, CancellationToken cancellationToken)
    {
        var item = await service.ObterSorteioPorIdAsync(idSorteio, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("sorteios")]
    public async Task<ActionResult<int>> CriarSorteioAsync([FromBody] SorteioUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertSorteioAsync(dto with { Id = 0 }, cancellationToken);
            return CreatedAtAction(nameof(ObterSorteioPorIdAsync), new { idSorteio = id }, id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("sorteios/{idSorteio:int}")]
    public async Task<ActionResult<int>> AtualizarSorteioAsync(int idSorteio, [FromBody] SorteioUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertSorteioAsync(dto with { Id = idSorteio }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("sorteios/{idSorteio:int}")]
    public async Task<ActionResult> RemoverSorteioAsync(int idSorteio, CancellationToken cancellationToken)
    {
        try
        {
            await service.RemoverSorteioAsync(idSorteio, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("filiais/{idFilial:int}/sorteios/participantes")]
    public async Task<ActionResult<List<ParticipanteSorteioDto>>> ListarParticipantesSorteioFilialAsync(int idFilial, CancellationToken cancellationToken)
        => Ok(await service.ListarParticipantesSorteioFilialAsync(idFilial, cancellationToken));

    [HttpGet("clientes/{idCliente:int}/sorteios/participantes")]
    public async Task<ActionResult<List<ParticipanteSorteioDto>>> ListarParticipantesSorteioClienteAsync(int idCliente, CancellationToken cancellationToken)
        => Ok(await service.ListarParticipantesSorteioClienteAsync(idCliente, cancellationToken));

    [HttpGet("filiais/{idFilial:int}/perguntas")]
    public async Task<ActionResult<List<PerguntaDto>>> ListarPerguntasFilialAsync(int idFilial, CancellationToken cancellationToken)
        => Ok(await service.ListarPerguntasFilialAsync(idFilial, cancellationToken));

    [HttpPost("perguntas")]
    public async Task<ActionResult<int>> CriarPerguntaAsync([FromBody] PerguntaUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertPerguntaAsync(dto with { IdPergunta = 0 }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("perguntas/{idPergunta:int}")]
    public async Task<ActionResult<int>> AtualizarPerguntaAsync(int idPergunta, [FromBody] PerguntaUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertPerguntaAsync(dto with { IdPergunta = idPergunta }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("perguntas/{idPergunta:int}")]
    public async Task<ActionResult> RemoverPerguntaAsync(int idPergunta, CancellationToken cancellationToken)
    {
        try
        {
            await service.RemoverPerguntaAsync(idPergunta, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("filiais/{idFilial:int}/ordens")]
    public async Task<ActionResult<List<OrdemGridItemDto>>> ListarOrdensGridFilialAsync(int idFilial, CancellationToken cancellationToken)
        => Ok(await service.ListarOrdensGridFilialAsync(idFilial, cancellationToken));

    [HttpPost("ordens")]
    public async Task<ActionResult<int>> CriarOrdemAsync([FromBody] OrdemUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertOrdemAsync(dto with { IdOrdem = 0 }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("ordens/{idOrdem:int}")]
    public async Task<ActionResult<int>> AtualizarOrdemAsync(int idOrdem, [FromBody] OrdemUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertOrdemAsync(dto with { IdOrdem = idOrdem }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("ordens/{idOrdem:int}")]
    public async Task<ActionResult> RemoverOrdemAsync(int idOrdem, CancellationToken cancellationToken)
    {
        try
        {
            await service.RemoverOrdemAsync(idOrdem, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("promocoes")]
    public async Task<ActionResult<int>> CriarPromocaoAsync([FromBody] PromocaoCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.CreatePromocaoAsync(dto, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("logins/avaliacao")]
    public async Task<ActionResult<LoginCreatedDto>> CriarLoginAvaliacaoAsync([FromBody] LoginAvaliacaoCreateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var login = await service.CriarLoginAvaliacaoAsync(dto, cancellationToken);
            return Ok(login);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private static PessoaDto MapPessoaDto(Funcionario x)
        => new(
            x.Id,
            x.IdCliente,
            x.IdFilial,
            x.Nome,
            x.Sobrenome,
            x.Profissao,
            x.Endereco,
            x.Bairro,
            x.Cidade,
            x.Rg,
            x.Cpf,
            x.DataNascimento,
            x.Foto,
            x.Estado,
            x.IdTipo,
            x.Tipo?.Nome,
            x.HoraEntrada,
            x.HoraSaida,
            x.ImgText,
            x.Status,
            x.Deletado);
}
