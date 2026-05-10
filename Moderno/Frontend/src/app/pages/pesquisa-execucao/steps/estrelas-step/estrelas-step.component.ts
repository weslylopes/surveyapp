import { Component, Input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';
import { RatingModule } from 'primeng/rating';
import { FormsModule } from '@angular/forms';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';

/**
 * Step de Estrelas: avaliação de 1 a 5 estrelas.
 * Correspondente ao tipo 'Estrelas' do legado (EstralaMedia).
 */
@Component({
  selector: 'app-estrelas-step',
  standalone: true,
  imports: [CommonModule, ButtonModule, RatingModule, FormsModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      <div class="rating-wrapper">
        <p-rating
          [ngModel]="notaValor"
          (ngModelChange)="onNotaChange($event)"
          [stars]="5"
          styleClass="rating-grande">
        </p-rating>

        <span class="nota-label">
          @if (notaSelecionada() > 0) {
            {{ labelNota(notaSelecionada()) }}
          } @else {
            Toque nas estrelas para avaliar
          }
        </span>
      </div>

      <button
        pButton
        type="button"
        label="Confirmar avaliação"
        icon="pi pi-check"
        severity="success"
        styleClass="p-button-rounded"
        [disabled]="notaSelecionada() === 0"
        (click)="confirmar()">
      </button>
    </div>
  `,
  styles: [`
    .step-container { display: flex; flex-direction: column; gap: 1.5rem; align-items: center; padding: 1rem; }
    .step-html { font-size: 1.2rem; text-align: center; }
    .step-descricao { color: var(--text-color-secondary); text-align: center; margin: 0; }
    .rating-wrapper { display: flex; flex-direction: column; align-items: center; gap: 0.75rem; }
    .nota-label { font-size: 1rem; color: var(--text-color-secondary); min-height: 1.5rem; }
    :host ::ng-deep .rating-grande .p-rating-icon { font-size: 2.5rem; }
  `]
})
export class EstrelasStepComponent implements ISurveyStep {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;

  onResposta: (resposta: RespostaLocal) => void = () => {};

  protected notaValor = 0;
  protected readonly notaSelecionada = signal(0);

  protected onNotaChange(nota: number): void {
    this.notaValor = nota;
    this.notaSelecionada.set(nota);
  }

  protected labelNota(nota: number): string {
    const labels: Record<number, string> = {
      1: '⭐ Muito ruim',
      2: '⭐⭐ Ruim',
      3: '⭐⭐⭐ Regular',
      4: '⭐⭐⭐⭐ Bom',
      5: '⭐⭐⭐⭐⭐ Excelente!'
    };
    return labels[nota] ?? '';
  }

  protected confirmar(): void {
    const nota = this.notaSelecionada();
    if (nota === 0) return;

    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor: String(nota),
      nota,
      idPessoa: null,
      idProduto: null
    };
    this.onResposta(resposta);
  }
}
