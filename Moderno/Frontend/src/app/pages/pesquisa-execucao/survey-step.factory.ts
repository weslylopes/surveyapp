import { Type } from '@angular/core';
import { PesquisaOrdemDto, RespostaLocal, CodigoTipoStep, TipoAvalia } from '../../core/pesquisa/pesquisa.models';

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
 * Registro central de componentes por CodigoTipoStep.
 * Todos os 7 tipos definidos no seed do backend estão mapeados aqui.
 */
export type SurveyStepRegistry = Partial<Record<CodigoTipoStep, Type<ISurveyStep>>>;

/**
 * Registro legado por TipoAvalia — mantido para compatibilidade com steps
 * criados antes da migração para CodigoTipoStep.
 * @deprecated Usar SurveyStepRegistry com CodigoTipoStep.
 */
export type LegacyStepRegistry = Partial<Record<TipoAvalia, Type<ISurveyStep>>>;
