using Moderno.Backend.Application.DTOs;
using Moderno.Backend.Domain.Entities;

namespace Moderno.Backend.Application.Services.Interfaces;

public interface IManagementApplicationService
{
    Task<ClienteDto?> ObterClientePorIdAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<List<ClienteDto>> ListarClientesAsync(CancellationToken cancellationToken = default);

    Task<FilialDto?> ObterFilialPorIdAsync(int idFilial, CancellationToken cancellationToken = default);
    Task<List<FilialDto>> ListarFiliaisPorClienteAsync(int idCliente, CancellationToken cancellationToken = default);

    Task<int> UpsertClienteAsync(ClienteUpsertDto dto, CancellationToken cancellationToken = default);
    Task<int> UpsertFilialAsync(FilialUpsertDto dto, CancellationToken cancellationToken = default);
    Task AtualizarConfiguracaoMobileFilialAsync(FilialMobileConfigDto dto, CancellationToken cancellationToken = default);

    Task<int> UpsertFuncionarioAsync(FuncionarioUpsertDto dto, CancellationToken cancellationToken = default);
    Task<FuncionarioDto?> ObterFuncionarioPorIdAsync(int idFuncionario, CancellationToken cancellationToken = default);
    Task<List<FuncionarioDto>> BuscarFuncionariosPorNomeAsync(int idFilial, string? nome, CancellationToken cancellationToken = default);
    Task InativarFuncionarioAsync(int idFuncionario, CancellationToken cancellationToken = default);

    Task<int> UpsertPessoaAsync(PessoaUpsertDto dto, CancellationToken cancellationToken = default);
    Task<PessoaDto?> ObterPessoaPorIdAsync(int idPessoa, CancellationToken cancellationToken = default);
    Task<List<PessoaDto>> BuscarPessoasPorNomeAsync(int idFilial, string? nome, CancellationToken cancellationToken = default);
    Task InativarPessoaAsync(int idPessoa, CancellationToken cancellationToken = default);

    Task<int> UpsertFuncaoAsync(FuncaoUpsertDto dto, CancellationToken cancellationToken = default);
    Task<List<FuncaoDto>> ListarFuncoesFilialAsync(int idFilial, bool somenteAtivas, CancellationToken cancellationToken = default);
    Task InativarFuncaoAsync(int idFuncao, CancellationToken cancellationToken = default);

    Task<int> UpsertTipoAsync(TipoUpsertDto dto, CancellationToken cancellationToken = default);
    Task<List<TipoDto>> ListarTiposFilialAsync(int idFilial, string? contexto, bool somenteAtivos, CancellationToken cancellationToken = default);
    Task InativarTipoAsync(int idTipo, CancellationToken cancellationToken = default);

    Task<int> UpsertPerguntaAsync(PerguntaUpsertDto dto, CancellationToken cancellationToken = default);
    Task<List<PerguntaDto>> ListarPerguntasFilialAsync(int idFilial, CancellationToken cancellationToken = default);
    Task RemoverPerguntaAsync(int idPergunta, CancellationToken cancellationToken = default);

    Task<int> UpsertOrdemAsync(OrdemUpsertDto dto, CancellationToken cancellationToken = default);
    Task<List<OrdemGridItemDto>> ListarOrdensGridFilialAsync(int idFilial, CancellationToken cancellationToken = default);
    Task RemoverOrdemAsync(int idOrdem, CancellationToken cancellationToken = default);

    Task<int> CreatePromocaoAsync(PromocaoCreateDto dto, CancellationToken cancellationToken = default);
    Task<LoginCreatedDto> CriarLoginAvaliacaoAsync(LoginAvaliacaoCreateDto dto, CancellationToken cancellationToken = default);

    Task<int> UpsertSorteioAsync(SorteioUpsertDto dto, CancellationToken cancellationToken = default);
    Task<SorteioDto?> ObterSorteioPorIdAsync(int idSorteio, CancellationToken cancellationToken = default);
    Task<List<SorteioDto>> ListarSorteiosAsync(int idFilial, CancellationToken cancellationToken = default);
    Task RemoverSorteioAsync(int idSorteio, CancellationToken cancellationToken = default);
    Task<List<ParticipanteSorteioDto>> ListarParticipantesSorteioFilialAsync(int idFilial, CancellationToken cancellationToken = default);
    Task<List<ParticipanteSorteioDto>> ListarParticipantesSorteioClienteAsync(int idCliente, CancellationToken cancellationToken = default);

    Task<List<Funcionario>> ListarFuncionariosFilialAsync(int idFilial, CancellationToken cancellationToken = default);
    Task<List<Funcionario>> ListarFuncionariosFilialHoraAsync(int idFilial, CancellationToken cancellationToken = default);
}
