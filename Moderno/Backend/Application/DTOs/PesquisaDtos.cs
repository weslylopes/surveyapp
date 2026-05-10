namespace Moderno.Backend.Application.DTOs;

// ── Pesquisa (template) ────────────────────────────────────────────────────

public record PesquisaDto(
    Guid Id,
    int IdCliente,
    int? IdFilial,
    string Nome,
    string? Descricao,
    string TipoPesquisa,
    Guid QrCodeGuid,
    string CriadoPor,
    bool Ativa,
    DateTime DataCriacao,
    DateTime? DataInicio,
    DateTime? DataFim,
    IReadOnlyList<PesquisaOrdemDto> Ordens
);

public record PesquisaOrdemDto(
    int Id,
    int IdPergunta,
    string HtmlPergunta,
    string DescricaoPergunta,
    int Sequencia,
    int IdTipoStep,
    string CodigoTipoStep,
    bool RequereAvaliacao,
    int? IdSorteio,
    string? Objeto
);

public record CriarPesquisaDto(
    string Nome,
    string? Descricao,
    string TipoPesquisa,
    DateTime? DataInicio,
    DateTime? DataFim,
    IReadOnlyList<CriarPesquisaOrdemDto> Ordens
);

public record CriarPesquisaOrdemDto(
    int IdPergunta,
    int Sequencia,
    int IdTipoStep,
    int? IdSorteio,
    string? Objeto
);

// ── Configuração por Filial ────────────────────────────────────────────────

public record ConfiguracaoPesquisaFilialDto(
    int Id,
    int IdFilial,
    Guid IdPesquisa,
    bool SalvamentoIncremental,
    int? TimeoutMinutos,
    bool Ativa
);

public record SalvarConfiguracaoFilialDto(
    Guid IdPesquisa,
    bool SalvamentoIncremental,
    int? TimeoutMinutos
);

// ── Contrato de configuração carregado pelo login AVALIACAO via QR Code ────

/// <summary>
/// Payload retornado ao perfil AVALIACAO ao fazer login.
/// Contém TUDO o que o frontend precisa para montar a pesquisa (Factory Pattern).
/// </summary>
public record ContratoPesquisaDto(
    Guid IdResultado,
    Guid QrCodeGuid,
    string NomePesquisa,
    string TipoPesquisa,
    bool SalvamentoIncremental,
    int? TimeoutMinutos,
    IReadOnlyList<PesquisaOrdemDto> Ordens
);

// ── Workflow de execução ────────────────────────────────────────────────────

public record IniciarPesquisaDto(
    Guid QrCodeGuid,
    string Origem = "QrCode"
);

public record IniciarPesquisaResultadoDto(
    Guid IdResultado,
    bool SalvamentoIncremental,
    int TotalPerguntas
);

public record ResponderPerguntaDto(
    Guid IdResultado,
    int IdPesquisaOrdem,
    int IdPergunta,
    string? Valor,
    int? Nota,
    int? IdPessoa,
    int? IdProduto,
    string? NumeroContribuinte
);

public record FinalizarPesquisaDto(
    Guid IdResultado,
    string? Indicacao,
    // Respostas em bulk — usadas quando SalvamentoIncremental = false
    IReadOnlyList<ResponderPerguntaDto>? Respostas
);

public record PesquisaConcluidaDto(
    Guid IdResultado,
    DateTime DataFim,
    string Mensagem
);

// ── Wizard de criação ─────────────────────────────────────────────────────

public record WizardContextoDto(
    IReadOnlyList<WizardPerguntaDto> Perguntas,
    IReadOnlyList<WizardPessoaDto> Pessoas,
    IReadOnlyList<WizardProdutoDto> Produtos,
    IReadOnlyList<WizardSorteioDto> Sorteios,
    IReadOnlyList<WizardTipoStepDto> TipoSteps
);

public record WizardPerguntaDto(int Id, string? HtmlPergunta, string? Descricao, int IdTipoStep, string CodigoTipoStep);
public record WizardPessoaDto(int Id, string? Nome, string? Sobrenome, int? IdTipo, string? NomeTipo);
public record WizardProdutoDto(int Id, string? Nome, string? Descricao, int? IdTipo, string? NomeTipo);
public record WizardSorteioDto(int Id, string Titulo, string? Descricao, string LabelCampo, string TipoCampo, bool Ativo);
public record WizardTipoStepDto(int Id, string Codigo, string Label, string? Descricao, string? Icone, bool RequereAvaliacao, bool RequereConfig, bool Ativo, int Ordem);
