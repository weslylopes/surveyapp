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

    [HttpGet("funcionarios/{idFuncionario:int}")]
    public async Task<ActionResult<FuncionarioDto>> ObterFuncionarioPorIdAsync(int idFuncionario, CancellationToken cancellationToken)
    {
        var item = await service.ObterFuncionarioPorIdAsync(idFuncionario, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("filiais/{idFilial:int}/funcionarios")]
    public async Task<ActionResult<List<FuncionarioDto>>> ListarFuncionariosAsync(
        int idFilial,
        [FromQuery] string? nome,
        [FromQuery] bool apenasTurno,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(nome))
        {
            return Ok(await service.BuscarFuncionariosPorNomeAsync(idFilial, nome, cancellationToken));
        }

        if (apenasTurno)
        {
            var turno = await service.ListarFuncionariosFilialHoraAsync(idFilial, cancellationToken);
            return Ok(turno.Select(MapFuncionarioDto).ToList());
        }

        var todos = await service.ListarFuncionariosFilialAsync(idFilial, cancellationToken);
        return Ok(todos.Select(MapFuncionarioDto).ToList());
    }

    [HttpPost("funcionarios")]
    public async Task<ActionResult<int>> CriarFuncionarioAsync([FromBody] FuncionarioUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertFuncionarioAsync(dto with { IdFuncionario = 0 }, cancellationToken);
            return CreatedAtAction(nameof(ObterFuncionarioPorIdAsync), new { idFuncionario = id }, id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("funcionarios/{idFuncionario:int}")]
    public async Task<ActionResult<int>> AtualizarFuncionarioAsync(int idFuncionario, [FromBody] FuncionarioUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertFuncionarioAsync(dto with { IdFuncionario = idFuncionario }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("funcionarios/{idFuncionario:int}")]
    public async Task<ActionResult> InativarFuncionarioAsync(int idFuncionario, CancellationToken cancellationToken)
    {
        try
        {
            await service.InativarFuncionarioAsync(idFuncionario, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("filiais/{idFilial:int}/funcoes")]
    public async Task<ActionResult<List<FuncaoDto>>> ListarFuncoesFilialAsync(int idFilial, [FromQuery] bool somenteAtivas = true, CancellationToken cancellationToken = default)
        => Ok(await service.ListarFuncoesFilialAsync(idFilial, somenteAtivas, cancellationToken));

    [HttpPost("funcoes")]
    public async Task<ActionResult<int>> CriarFuncaoAsync([FromBody] FuncaoUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertFuncaoAsync(dto with { IdFuncao = 0 }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("funcoes/{idFuncao:int}")]
    public async Task<ActionResult<int>> AtualizarFuncaoAsync(int idFuncao, [FromBody] FuncaoUpsertDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.UpsertFuncaoAsync(dto with { IdFuncao = idFuncao }, cancellationToken);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("funcoes/{idFuncao:int}")]
    public async Task<ActionResult> InativarFuncaoAsync(int idFuncao, CancellationToken cancellationToken)
    {
        try
        {
            await service.InativarFuncaoAsync(idFuncao, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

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

    private static FuncionarioDto MapFuncionarioDto(Funcionario x)
        => new(
            x.IdFuncionario,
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
            x.Funcao,
            x.HoraEntrada,
            x.HoraSaida,
            x.ImgText,
            x.Status,
            x.Deletado);
}
