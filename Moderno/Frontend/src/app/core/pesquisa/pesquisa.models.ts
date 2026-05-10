// ── DTOs espelhados do backend (PesquisaDtos.cs) ──────────────────────────

/** Códigos de tipo de step conforme TipoStep seedado no backend */
export type CodigoTipoStep =
  | 'SelecaoPessoa'
  | 'SelecaoProduto'
  | 'SimNao'
  | 'Humor'
  | 'Estrelas'
  | 'Indicacao'
  | 'Sorteio';

/** @deprecated Manter apenas para compatibilidade com steps legados ainda não migrados */
export type TipoAvalia = 'SimNao' | 'Humor' | 'Estrelas' | 'Estrela';

export interface PesquisaOrdemDto {
  id: number;
  idPergunta: number;
  htmlPergunta: string;
  descricaoPergunta: string;
  sequencia: number;
  /** Código semântico do tipo de step — usado pelo Factory Pattern */
  codigoTipoStep: CodigoTipoStep;
  idTipoStep: number;
  /** @deprecated Usar codigoTipoStep */
  tipoAvalia?: TipoAvalia;
  objeto: string | null;
  requereAvaliacao: boolean;
}

export interface PesquisaDto {
  id: string;
  idCliente: number;
  idFilial: number | null;
  nome: string;
  descricao: string | null;
  tipoPesquisa: string;
  qrCodeGuid: string;
  ativa: boolean;
  dataCriacao: string;
  /** Perfil que criou a pesquisa: 'MATRIZ' | 'FILIAL' */
  criadoPor: string | null;
  dataInicio: string | null;
  dataFim: string | null;
  ordens: PesquisaOrdemDto[];
}

export interface CriarPesquisaOrdemDto {
  idPergunta: number;
  sequencia: number;
  idTipoStep: number;
  objeto: string | null;
}

export interface CriarPesquisaDto {
  nome: string;
  descricao: string | null;
  tipoPesquisa: string;
  dataInicio: string | null;
  dataFim: string | null;
  ordens: CriarPesquisaOrdemDto[];
}

export interface WizardTipoStepDto {
  id: number;
  codigo: CodigoTipoStep;
  label: string;
  descricao: string | null;
  icone: string | null;
  requereAvaliacao: boolean;
  requereConfig: boolean;
  ativo: boolean;
  ordem: number;
}

/** @deprecated Usar WizardTipoStepDto */
export type TipoStepDto = WizardTipoStepDto;

// ── Contexto do Wizard ─────────────────────────────────────────────────────

export interface WizardPerguntaDto {
  id: number;
  htmlPergunta: string | null;
  descricao: string | null;
  idTipoStep: number;
  codigoTipoStep: CodigoTipoStep;
}

export interface WizardPessoaDto {
  id: number;
  nome: string | null;
  sobrenome: string | null;
  idTipo: number | null;
  nomeTipo: string | null;
}

export interface WizardProdutoDto {
  id: number;
  nome: string | null;
  descricao: string | null;
  idTipo: number | null;
  nomeTipo: string | null;
}

export interface WizardSorteioDto {
  id: number;
  titulo: string;
  descricao: string | null;
  labelCampo: string;
  tipoCampo: string;
  ativo: boolean;
}

export interface WizardTipoStepDto {
  id: number;
  codigo: CodigoTipoStep;
  label: string;
  descricao: string | null;
  icone: string | null;
  requereAvaliacao: boolean;
  requereConfig: boolean;
  ativo: boolean;
  ordem: number;
}

export interface WizardContextoDto {
  perguntas: WizardPerguntaDto[];
  pessoas: WizardPessoaDto[];
  produtos: WizardProdutoDto[];
  sorteios: WizardSorteioDto[];
  tipoSteps: WizardTipoStepDto[];
}

/** @deprecated Usar WizardPerguntaDto */
export interface PerguntaResumoDto {
  id: number;
  htmlPergunta: string;
  descricaoPergunta: string;
  idTipoStep: number;
  codigoTipoStep: CodigoTipoStep;
}

// ── Configuração por Filial ────────────────────────────────────────────────

export interface SalvarConfiguracaoFilialDto {
  idPesquisa: string;
  salvamentoIncremental: boolean;
  timeoutMinutos: number | null;
}

export interface ConfiguracaoPesquisaFilialDto {
  id: number;
  idFilial: number;
  idPesquisa: string;
  salvamentoIncremental: boolean;
  timeoutMinutos: number | null;
  ativa: boolean;
}

// ── Contrato carregado pelo perfil AVALIACAO via QR Code ──────────────────

/**
 * Contrato completo da pesquisa retornado pelo backend.
 * O frontend usa este contrato para montar dinamicamente os steps (Factory Pattern).
 */
export interface ContratoPesquisaDto {
  idResultado: string;
  qrCodeGuid: string;
  nomePesquisa: string;
  tipoPesquisa: string;
  salvamentoIncremental: boolean;
  timeoutMinutos: number | null;
  ordens: PesquisaOrdemDto[];
}

// ── Workflow de execução ───────────────────────────────────────────────────

export interface IniciarPesquisaDto {
  qrCodeGuid: string;
  origem?: string;
}

export interface IniciarPesquisaResultadoDto {
  idResultado: string;
  salvamentoIncremental: boolean;
  totalPerguntas: number;
}

export interface ResponderPerguntaDto {
  idResultado: string;
  idPesquisaOrdem: number;
  idPergunta: number;
  valor: string | null;
  nota: number | null;
  /** Pessoa avaliada neste step (ex: SelecaoPessoa) */
  idPessoa: number | null;
  /** Produto avaliado neste step (ex: SelecaoProduto) */
  idProduto: number | null;
  /** @deprecated Usar idPessoa */
  idFuncionario?: number | null;
}

export interface FinalizarPesquisaDto {
  idResultado: string;
  indicacao: string | null;
  /** Número para participação em sorteio (CPF, etc.) */
  numeroContribuinte: string | null;
  /** Respostas em bulk — preenchido quando salvamentoIncremental = false */
  respostas: ResponderPerguntaDto[] | null;
}

export interface PesquisaConcluidaDto {
  idResultado: string;
  dataFim: string;
  mensagem: string;
}

// ── Estado local da execução (gerenciado por Signal) ─────────────────────

export interface RespostaLocal {
  idPesquisaOrdem: number;
  idPergunta: number;
  valor: string | null;
  nota: number | null;
  idPessoa: number | null;
  idProduto: number | null;
}
