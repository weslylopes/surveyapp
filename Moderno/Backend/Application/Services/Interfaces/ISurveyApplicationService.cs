using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Domain.Entities;

namespace Moderno.Backend.Application.Services.Interfaces;

public interface ISurveyApplicationService
{
    Task<List<Ordem>> ObterOrdensFilialAsync(int idFilial, CancellationToken cancellationToken = default);
    string ResolverRotaPorOrdem(Ordem ordem);
    Task<FuncionarioSelectionResultDto> ObterFuncionariosParaSelecaoAsync(int idFilial, string objetoOrdem, CancellationToken cancellationToken = default);
    Task GravarRespostasAsync(List<SurveyAnswerDto> respostas, string indicacao, CancellationToken cancellationToken = default);
}
