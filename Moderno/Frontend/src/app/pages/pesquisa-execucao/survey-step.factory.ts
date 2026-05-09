import { Type } from '@angular/core';
import { PesquisaOrdemDto, RespostaLocal, TipoAvalia } from '../../core/pesquisa/pesquisa.models';

/**
 * Contrato que todo componente de step de pesquisa deve implementar.
 * O Factory Pattern garante que novos tipos podem ser adicionados
 * sem modificar o código de execução existente.
 */
export interface ISurveyStep {
  /** Configuração da pergunta atual (sequência, tipo, html) */
  ordem: PesquisaOrdemDto;
  /** Emite a resposta quando o usuário conclui o step */
  onResposta: (resposta: RespostaLocal) => void;
}

/**
 * Registro central de componentes por TipoAvalia.
 * Para adicionar um novo tipo: crie o componente e adicione uma entrada aqui.
 */
export type SurveyStepRegistry = Record<TipoAvalia, Type<ISurveyStep>>;
