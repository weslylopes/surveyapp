import { CodigoTipoStep } from '../../../core/pesquisa/pesquisa.models';

// ── Estado completo do Wizard de Criação de Pesquisa ────────────────────────

export type TipoPesquisa = 'Satisfacao' | 'Humor' | 'Estrelas';
export type TipoCampoSorteio = 'Texto' | 'Numero';

export interface SorteioInlineData {
  titulo: string;
  descricao: string | null;
  imagem: string | null;
  labelCampo: string;
  tipoCampo: TipoCampoSorteio;
}

/** Step dentro da sequência do wizard */
export interface WizardStep {
  /** UUID local para identificação na lista (não é id do backend) */
  uid: string;
  idTipoStep: number;
  codigoTipoStep: CodigoTipoStep;
  label: string;
  icone: string;

  /** Para SimNao / Humor / Estrelas: id da pergunta selecionada */
  idPergunta: number | null;
  htmlPergunta: string | null;

  /** Campo objeto adicional (ex: "Atendimento") */
  objeto: string | null;

  /** Para Sorteio: sorteio existente ou inline */
  idSorteio: number | null;
  sorteioInline: SorteioInlineData | null;

  /** Computed pelo serviço de validação */
  valido: boolean;
  erros: string[];
}

/** Estado completo do wizard — armazenado em signals */
export interface WizardState {
  etapaAtual: number;
  identidade: {
    nome: string;
    descricao: string | null;
    tipoPesquisa: TipoPesquisa | null;
    dataInicio: string | null;
    dataFim: string | null;
  };
  steps: WizardStep[];
  configuracao: {
    salvamentoIncremental: boolean;
    timeoutMinutos: number | null;
  };
}
