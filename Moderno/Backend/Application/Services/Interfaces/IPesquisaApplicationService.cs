using Moderno.Backend.Application.DTOs;

namespace Moderno.Backend.Application.Services.Interfaces;

/// <summary>
/// Contrato de serviço para o ciclo completo de Pesquisas:
/// criação de templates, configuração por Filial e execução pelo participante.
/// </summary>
public interface IPesquisaApplicationService
{
    // ── Gerenciamento de templates (MATRIZ/FILIAL) ─────────────────────────

    /// <summary>
    /// Lista pesquisas visíveis ao tenant atual.
    /// FILIAL: vê suas próprias + as Defaults da Empresa.
    /// MATRIZ: vê todas da Empresa.
    /// </summary>
    Task<IReadOnlyList<PesquisaDto>> ListarPesquisasAsync(CancellationToken ct = default);

    Task<PesquisaDto?> ObterPesquisaPorIdAsync(Guid id, CancellationToken ct = default);

    Task<PesquisaDto> CriarPesquisaAsync(CriarPesquisaDto dto, CancellationToken ct = default);

    Task<WizardContextoDto> ObterContextoWizardAsync(CancellationToken ct = default);

    Task<PesquisaDto> AtualizarOrdensPesquisaAsync(Guid id, IReadOnlyList<CriarPesquisaOrdemDto> ordens, CancellationToken ct = default);

    Task<bool> DesativarPesquisaAsync(Guid id, CancellationToken ct = default);

    // ── Configuração por Filial ────────────────────────────────────────────

    /// <summary>
    /// Salva (ou atualiza) a configuração de uma pesquisa para a Filial do tenant atual.
    /// Implementa o override da herança: Filial > Empresa Default.
    /// </summary>
    Task<ConfiguracaoPesquisaFilialDto> SalvarConfiguracaoFilialAsync(SalvarConfiguracaoFilialDto dto, CancellationToken ct = default);

    // ── Workflow de execução pelo participante ────────────────────────────

    /// <summary>
    /// Carrega o contrato completo da pesquisa a partir do QR Code GUID.
    /// Garante que o login AVALIACAO acessa apenas a configuração da Filial detentora.
    /// </summary>
    Task<ContratoPesquisaDto> CarregarContratoPorQrCodeAsync(Guid qrCodeGuid, CancellationToken ct = default);

    /// <summary>Inicia uma sessão de pesquisa e retorna o ID do Resultado (GUID).</summary>
    Task<IniciarPesquisaResultadoDto> IniciarPesquisaAsync(IniciarPesquisaDto dto, CancellationToken ct = default);

    /// <summary>
    /// Salva a resposta de uma pergunta individual (modo incremental, passo a passo).
    /// Idempotente: uma segunda chamada para o mesmo IdResultado/IdPergunta atualiza a resposta.
    /// </summary>
    Task ResponderPerguntaAsync(ResponderPerguntaDto dto, CancellationToken ct = default);

    /// <summary>
    /// Finaliza a sessão.
    /// - Modo atômico: recebe todas as respostas neste payload e persiste em uma única transação.
    /// - Modo incremental: apenas marca a sessão como Concluida.
    /// </summary>
    Task<PesquisaConcluidaDto> FinalizarPesquisaAsync(FinalizarPesquisaDto dto, CancellationToken ct = default);
}
