using Microsoft.EntityFrameworkCore;
using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Application.Services.Interfaces;
using Moderno.Backend.Domain.Entities;
using Moderno.Backend.Domain.Persistence;
using System.Globalization;

namespace Moderno.Backend.Application.Services;

public class SurveyApplicationService(AppDbContext context) : ISurveyApplicationService
{
    public Task<List<Ordem>> ObterOrdensFilialAsync(int idFilial, CancellationToken cancellationToken = default)
        => context.Ordens
            .AsNoTracking()
            .Include(x => x.Pergunta)
            .Where(x => x.IdFilial == idFilial)
            .OrderBy(x => x.Sequencia)
            .ToListAsync(cancellationToken);

    public string ResolverRotaPorOrdem(Ordem ordem)
    {
        return ordem.Definicao switch
        {
            "Selecionar Funcionário" => "/APP/FuncionarioAPP.aspx",
            "Avaliar Objeto" when ordem.TipoAvalia == "Humor" => "/APP/SatisfacaoAPP.aspx",
            "Avaliar Objeto" when ordem.TipoAvalia == "Estrela" => "/APP/EstrelasAPP.aspx",
            "Avaliar Objeto" when ordem.TipoAvalia == "SimNao" => "/APP/IndicarAPP.aspx",
            "Indicação" => "/APP/IndicarAPP.aspx",
            "Agradecimento" => "/APP/AgradecimentoAPP.aspx",
            "Agradecimento com Prémio" => "/APP/AgradecimentoPromocaoAPP.aspx",
            "Boas Vindas" => "/APP/IndexAPP.aspx",
            _ => "/APP/IndexAPP.aspx"
        };
    }

    public async Task<FuncionarioSelectionResultDto> ObterFuncionariosParaSelecaoAsync(int idFilial, string objetoOrdem, CancellationToken cancellationToken = default)
    {
        var funcionariosAtivos = await context.Funcionarios
            .AsNoTracking()
            .Where(x => x.IdFilial == idFilial && !x.Deletado && x.Status == "ATIVO")
            .OrderBy(x => x.Nome)
            .ThenBy(x => x.Sobrenome)
            .ToListAsync(cancellationToken);

        var filtrados = funcionariosAtivos
            .Where(x => IsInsideWorkShift(x.HoraEntrada, x.HoraSaida))
            .Where(x => string.Equals(x.Funcao, objetoOrdem, StringComparison.OrdinalIgnoreCase))
            .Select(MapFuncionarioDto)
            .ToList();

        if (filtrados.Count == 1)
        {
            return new FuncionarioSelectionResultDto("auto-select", filtrados[0], filtrados);
        }

        if (filtrados.Count == 0)
        {
            var acao = string.Equals(objetoOrdem, "Caixa", StringComparison.OrdinalIgnoreCase)
                ? "skip-step"
                : "restart-flow";

            return new FuncionarioSelectionResultDto(acao, null, filtrados);
        }

        return new FuncionarioSelectionResultDto("manual-select", null, filtrados);
    }

    public async Task GravarRespostasAsync(List<SurveyAnswerDto> respostas, string indicacao, CancellationToken cancellationToken = default)
    {
        if (respostas.Count == 0)
        {
            return;
        }

        var dataAtual = DateTime.Now;
        var itens = new List<Principal>();
        foreach (var resposta in respostas)
        {
            if (string.IsNullOrWhiteSpace(resposta.Objeto))
                throw new Exception("Erro ao atribuir informação no objeto: Objeto de pesquisa!");
            if (string.IsNullOrWhiteSpace(resposta.TipoPesquisa))
                throw new Exception("Erro ao atribuir informação no objeto:Tipo de pergunta!");
            if (resposta.IdCliente == 0)
                throw new Exception("Erro ao atribuir informação no objeto: Id Cliente!");
            if (resposta.IdFilial == 0)
                throw new Exception("Erro ao atribuir informação no objeto: Id Filial!");
            if (resposta.IdObjeto == 0)
                throw new Exception("Erro ao atribuir informação no objeto: Id Objeto!");

            itens.Add(new Principal
            {
                IdCliente = resposta.IdCliente,
                IdFilial = resposta.IdFilial,
                IdObjeto = resposta.IdObjeto,
                Objeto = resposta.Objeto,
                TipoPesquisa = resposta.TipoPesquisa,
                Nota = resposta.Nota,
                Indicacao = indicacao,
                Data = dataAtual
            });
        }

        await context.Principais.AddRangeAsync(itens, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static bool IsInsideWorkShift(string? horaEntrada, string? horaSaida)
    {
        if (!TryParseHora(horaEntrada, out var entrada) || !TryParseHora(horaSaida, out var saida))
        {
            return true;
        }

        var agora = int.Parse(DateTime.Now.ToString("HHmm", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        return agora >= entrada && agora <= saida;
    }

    private static bool TryParseHora(string? valor, out int hora)
    {
        hora = 0;
        if (string.IsNullOrWhiteSpace(valor))
        {
            return false;
        }

        var normalizado = valor.Replace(":", string.Empty).Trim();
        return int.TryParse(normalizado, NumberStyles.Integer, CultureInfo.InvariantCulture, out hora);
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
