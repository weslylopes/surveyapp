import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';

/**
 * Step de Satisfação: botões Positivo (👍) e Negativo (👎).
 * Correspondente ao tipo 'SimNao' do legado (IndPosNeg).
 */
@Component({
  selector: 'app-sim-nao-step',
  standalone: true,
  imports: [CommonModule, ButtonModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      <div class="sim-nao-acoes">
        <button
          pButton
          type="button"
          icon="pi pi-thumbs-up"
          label="Sim / Positivo"
          severity="success"
          size="large"
          styleClass="p-button-rounded w-full"
          (click)="responder('Positivo')">
        </button>

        <button
          pButton
          type="button"
          icon="pi pi-thumbs-down"
          label="Não / Negativo"
          severity="danger"
          size="large"
          styleClass="p-button-rounded w-full"
          (click)="responder('Negativo')">
        </button>
      </div>
    </div>
  `,
  styles: [`
    .step-container { display: flex; flex-direction: column; gap: 1.5rem; align-items: center; padding: 1rem; }
    .step-html { font-size: 1.2rem; text-align: center; }
    .step-descricao { color: var(--text-color-secondary); text-align: center; margin: 0; }
    .sim-nao-acoes { display: flex; flex-direction: column; gap: 1rem; width: 100%; max-width: 320px; }
  `]
})
export class SimNaoStepComponent implements ISurveyStep {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;
  @Output() respondidoEvent = new EventEmitter<RespostaLocal>();

  onResposta: (resposta: RespostaLocal) => void = () => {};

  responder(valor: 'Positivo' | 'Negativo'): void {
    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor,
      nota: valor === 'Positivo' ? 1 : 0,
      idPessoa: null,
      idProduto: null
    };
    this.onResposta(resposta);
    this.respondidoEvent.emit(resposta);
  }
}
