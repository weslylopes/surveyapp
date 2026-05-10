namespace Moderno.Backend.Application.DTOs;

public sealed record LoginRequestDto(string Login, string Senha);
public sealed record LoginResultDto(int? IdLogin, string? TipoAcesso, int? IdFilial, int? IdCliente);
public sealed record LoginAvaliacaoCreateDto(string Login, string Senha, string ConfirmarSenha, int IdFilial, int IdCliente);
public sealed record LoginCreatedDto(int IdLogin, string LoginNome, string TipoAcesso, int? IdFilial, int? IdCliente);

public sealed record ClienteUpsertDto(
    int IdCliente,
    string? RazaoSocial,
    string? NomeFantasia,
    string? RamoAtividade,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Login,
    string? Senha,
    string? Rg,
    string? CpfCnpj,
    DateTime DataCadastro,
    string? Status,
    string? Foto,
    string? Estado,
    string? IpServidor,
    string? Porta);

public sealed record ClienteDto(
    int IdCliente,
    string? RazaoSocial,
    string? NomeFantasia,
    string? RamoAtividade,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Login,
    string? Rg,
    string? CpfCnpj,
    DateTime DataCadastro,
    string? Status,
    string? Foto,
    string? Estado,
    string? IpServidor,
    string? Porta);

public sealed record FilialUpsertDto(
    int IdFilial,
    int IdCliente,
    string? RazaoSocial,
    string? NomeFantasia,
    string? RamoAtividade,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Login,
    string? Senha,
    string? Rg,
    string? CpfCnpj,
    DateTime DataCadastro,
    string? Status,
    string? Numero,
    string? Estado,
    string? Fonte,
    string? LoopImport,
    string? LoopExport,
    string? TimeImport,
    string? TimeExport,
    string? Terminal);

public sealed record FilialMobileConfigDto(
    int IdFilial,
    string? Fonte,
    bool LoopImport,
    bool LoopExport,
    string? TimeImport,
    string? TimeExport);

public sealed record FilialDto(
    int IdFilial,
    int IdCliente,
    string? RazaoSocial,
    string? NomeFantasia,
    string? RamoAtividade,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Rg,
    string? CpfCnpj,
    DateTime DataCadastro,
    string? Status,
    string? Numero,
    string? Estado,
    string? Fonte,
    string? LoopImport,
    string? LoopExport,
    string? TimeImport,
    string? TimeExport,
    string? Terminal,
    string? IpServidor,
    string? Porta);

public sealed record FuncionarioUpsertDto(
    int IdFuncionario,
    int IdCliente,
    int IdFilial,
    string? Nome,
    string? Sobrenome,
    string? Profissao,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Rg,
    string? Cpf,
    DateTime DataNascimento,
    string? Foto,
    string? Estado,
    string? Funcao,
    string? HoraEntrada,
    string? HoraSaida,
    string? ImgText,
    string? Status);

public sealed record FuncionarioDto(
    int IdFuncionario,
    int IdCliente,
    int IdFilial,
    string? Nome,
    string? Sobrenome,
    string? Profissao,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Rg,
    string? Cpf,
    DateTime DataNascimento,
    string? Foto,
    string? Estado,
    string? Funcao,
    string? HoraEntrada,
    string? HoraSaida,
    string? ImgText,
    string? Status,
    bool Deletado);

public sealed record FuncionarioSelectionResultDto(
    string Acao,
    FuncionarioDto? SelecionadoAutomaticamente,
    List<FuncionarioDto> Candidatos);

public sealed record PessoaUpsertDto(
    int IdPessoa,
    int IdCliente,
    int IdFilial,
    string? Nome,
    string? Sobrenome,
    string? Profissao,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Rg,
    string? Cpf,
    DateTime DataNascimento,
    string? Foto,
    string? Estado,
    int? IdTipo,
    string? HoraEntrada,
    string? HoraSaida,
    string? ImgText,
    string? Status);

public sealed record PessoaDto(
    int IdPessoa,
    int IdCliente,
    int IdFilial,
    string? Nome,
    string? Sobrenome,
    string? Profissao,
    string? Endereco,
    string? Bairro,
    string? Cidade,
    string? Rg,
    string? Cpf,
    DateTime DataNascimento,
    string? Foto,
    string? Estado,
    int? IdTipo,
    string? NomeTipo,
    string? HoraEntrada,
    string? HoraSaida,
    string? ImgText,
    string? Status,
    bool Deletado);

public sealed record FuncaoUpsertDto(int IdFuncao, int IdCliente, int IdFilial, string? Nome, bool Inativo);
public sealed record FuncaoDto(int IdFuncao, int IdCliente, int IdFilial, string? Nome, bool Inativo);
public sealed record TipoUpsertDto(int IdTipo, int IdCliente, int IdFilial, string? Nome, string Contexto, bool Ativo);
public sealed record TipoDto(int IdTipo, int IdCliente, int IdFilial, string? Nome, string Contexto, bool Ativo);

public sealed record PerguntaUpsertDto(int IdPergunta, int IdFilial, string? Html, string? Descricao);
public sealed record PerguntaDto(int IdPergunta, int IdFilial, string? Html, string? Descricao);

public sealed record OrdemUpsertDto(int IdOrdem, int IdFilial, int IdPergunta, string? Definicao, int Sequencia, string? TipoAvalia, string? Objeto);
public sealed record OrdemGridItemDto(int IdOrdem, int IdPergunta, int Ordem, string? Definicao, string? Texto, string? Objeto, string? TipoPesquisa);

public sealed record PromocaoCreateDto(int IdCliente, int IdFilial, string? Telefone, DateTime Data);

public sealed record PrincipalItemDto(int IdCliente, int IdFilial, int IdObjeto, string? Objeto, string? TipoPesquisa, string? Nota, DateTime Data);
public sealed record SurveyAnswerDto(int IdCliente, int IdFilial, int IdObjeto, string Objeto, string TipoPesquisa, string Nota);

public sealed record ProgressBarDto(string? Style, string? Label);
public sealed record FuncionarioHumorSummaryDto(
    int IdFuncionario,
    string? NomeFuncionario,
    string? Foto,
    string? NumeroAvaliacoes,
    ProgressBarDto MuitoRuim,
    ProgressBarDto Ruim,
    ProgressBarDto Bom,
    ProgressBarDto Excelente,
    ProgressBarDto Estrela);

public sealed record ChartExDto(string Name, List<decimal> Data, List<string>? Mes);
public sealed record IndicacaoResumoDto(int IdFuncionario, decimal Positivo, decimal Negativo, string? NomeFuncionario);
public sealed record FuncionarioHumorPeriodoDto(
    int IdFuncionario,
    string? NomeFuncionario,
    string? Foto,
    string? NumeroAvaliacoes,
    ProgressBarDto MuitoRuim,
    ProgressBarDto Ruim,
    ProgressBarDto Bom,
    ProgressBarDto Excelente);

public sealed record IndicacaoRelacionadaDto(
    int IdFuncionario,
    string? NomeFuncionario,
    string? Foto,
    string? Profissao,
    decimal Positivo,
    decimal Negativo,
    decimal Total);

public sealed record FilialIndicacaoMensalDto(List<decimal> Positivo, List<decimal> Negativo);

public sealed record FilialHumorResumoDto(
    int IdFilial,
    decimal Pessimo,
    decimal Mau,
    decimal Bom,
    decimal Otimo,
    decimal EstrelaWidth,
    decimal EstrelaMedia);

public sealed record FilialDashboardDto(
    int IdFilial,
    string? NomeFilial,
    decimal Pessimo,
    decimal Mau,
    decimal Bom,
    decimal Otimo,
    decimal EstrelaWidth,
    decimal EstrelaMedia,
    decimal Positivo,
    decimal Negativo,
    decimal PercentualPositivo,
    decimal PercentualNegativo);

public sealed record SorteioUpsertDto(
    int Id,
    int IdFilial,
    int IdCliente,
    string Titulo,
    string? Descricao,
    string? Imagem,
    string LabelCampo,
    string TipoCampo,
    bool Ativo);

public sealed record SorteioDto(
    int Id,
    int IdFilial,
    int IdCliente,
    string Titulo,
    string? Descricao,
    string? Imagem,
    string LabelCampo,
    string TipoCampo,
    bool Ativo,
    DateTime DataCriacao);

public sealed record ParticipanteSorteioDto(
    int Id,
    int IdSorteio,
    Guid IdPesquisa,
    int IdFilial,
    Guid IdResultado,
    string NumeroContribuinte,
    DateTime DataParticipacao);
