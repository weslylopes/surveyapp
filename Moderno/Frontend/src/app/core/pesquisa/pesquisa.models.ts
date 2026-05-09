// ── DTOs espelhados do backend (PesquisaDtos.cs) ──────────────────────────

export interface PesquisaOrdemDto {
  id: number;
  idPergunta: number;
  htmlPergunta: string;
  descricaoPergunta: string;
  sequencia: number;
  /** 'SimNao' | 'Humor' | 'Estrelas' — usado pelo Factory Pattern */
  tipoAvalia: TipoAvalia;
  objeto: string | null;
}

export type TipoAvalia = 'SimNao' | 'Humor' | 'Estrelas' | 'Estrela';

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
  ordens: PesquisaOrdemDto[];
}

export interface CriarPesquisaOrdemDto {
  idPergunta: number;
  sequencia: number;
  tipoAvalia: TipoAvalia;
  objeto: string | null;
}

export interface CriarPesquisaDto {
  nome: string;
  descricao: string | null;
  tipoPesquisa: string;
  ordens: CriarPesquisaOrdemDto[];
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
  idFuncionario: number | null;
}

export interface FinalizarPesquisaDto {
  idResultado: string;
  indicacao: string | null;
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
  idFuncionario: number | null;
}
