import { Component, Input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { TextareaModule } from 'primeng/textarea';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';

/**
 * Step de Indicação: campo de texto livre onde o participante
 * pode indicar alguém, deixar um comentário, ou escrever uma sugestão.
 * Correspondente ao tipo 'Indicacao' do TipoStep.
 */
@Component({
  selector: 'app-indicacao-step',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonModule, TextareaModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      <div class="campo-wrapper">
        <textarea
          pTextarea
          [rows]="4"
          [autoResize]="true"
          class="campo-indicacao"
          placeholder="Escreva sua indicação ou comentário aqui…"
          [ngModel]="texto()"
          (ngModelChange)="texto.set($event)">
        </textarea>

        <div class="acoes">
          <button pButton type="button" label="Pular" severity="secondary" icon="pi pi-forward"
            styleClass="p-button-outlined" (click)="pular()">
          </button>
          <button pButton type="button" label="Confirmar" severity="success" icon="pi pi-check"
            [disabled]="!texto().trim()" (click)="confirmar()">
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .step-container { display: flex; flex-direction: column; gap: 1.5rem; align-items: center; padding: 1rem; }
    .step-html { font-size: 1.2rem; text-align: center; }
    .step-descricao { color: var(--text-color-secondary); text-align: center; margin: 0; }
    .campo-wrapper { width: 100%; max-width: 480px; display: flex; flex-direction: column; gap: 1rem; }
    .campo-indicacao { width: 100%; resize: vertical; }
    .acoes { display: flex; gap: 0.75rem; justify-content: flex-end; }
  `]
})
export class IndicacaoStepComponent implements ISurveyStep {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;

  onResposta: (resposta: RespostaLocal) => void = () => {};

  protected readonly texto = signal('');

  protected confirmar(): void {
    this.emitirResposta(this.texto().trim());
  }

  protected pular(): void {
    this.emitirResposta(null);
  }

  private emitirResposta(valor: string | null): void {
    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor,
      nota: null,
      idPessoa: null,
      idProduto: null
    };
    this.onResposta(resposta);
  }
}
