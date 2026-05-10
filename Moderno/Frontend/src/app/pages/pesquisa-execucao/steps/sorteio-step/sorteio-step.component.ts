import { Component, Input, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';

/** Estrutura serializada no campo `objeto` da PesquisaOrdem para steps de Sorteio */
interface SorteioConfig {
  idSorteio?: number;
  titulo?: string;
  descricao?: string;
  imagem?: string;
  labelCampo?: string;
  tipoCampo?: 'Texto' | 'Numero';
}

/**
 * Step de Sorteio: exibe informações do sorteio e coleta o campo de participação
 * configurável (ex: CPF, e-mail, número de cliente).
 * Correspondente ao tipo 'Sorteio' do TipoStep.
 */
@Component({
  selector: 'app-sorteio-step',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonModule, InputTextModule, InputNumberModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      @if (config()) {
        <div class="sorteio-card">
          @if (config()!.imagem) {
            <img [src]="config()!.imagem" alt="Imagem do sorteio" class="sorteio-imagem" />
          } @else {
            <div class="sorteio-icon">🎟️</div>
          }

          <h3 class="sorteio-titulo">{{ config()!.titulo ?? 'Sorteio' }}</h3>
          @if (config()!.descricao) {
            <p class="sorteio-descricao">{{ config()!.descricao }}</p>
          }

          <div class="campo-wrapper">
            <label class="campo-label">{{ config()!.labelCampo ?? 'Número de participação' }}</label>

            @if (config()!.tipoCampo === 'Numero') {
              <p-inputNumber
                class="campo-input"
                styleClass="w-full"
                [useGrouping]="false"
                [placeholder]="'Informe seu ' + (config()!.labelCampo ?? 'CPF')"
                [ngModel]="valorNumero()"
                (ngModelChange)="valorNumero.set($event)">
              </p-inputNumber>
            } @else {
              <input
                pInputText
                class="w-full campo-input"
                [placeholder]="'Informe seu/sua ' + (config()!.labelCampo ?? 'código')"
                [ngModel]="valorTexto()"
                (ngModelChange)="valorTexto.set($event)" />
            }
          </div>

          <div class="acoes">
            <button pButton type="button" label="Pular sorteio" severity="secondary" icon="pi pi-forward"
              class="p-button-outlined" (click)="pular()">
            </button>
            <button pButton type="button" label="Participar" severity="success" icon="pi pi-ticket"
              [disabled]="!valorPreenchido()" (click)="confirmar()">
            </button>
          </div>
        </div>
      } @else {
        <p class="sem-config">Configuração de sorteio não encontrada neste step.</p>
        <button pButton type="button" label="Continuar" severity="secondary" (click)="pular()"></button>
      }
    </div>
  `,
  styles: [`
    .step-container { display: flex; flex-direction: column; gap: 1.5rem; align-items: center; padding: 1rem; }
    .step-html { font-size: 1.2rem; text-align: center; }
    .step-descricao { color: var(--text-color-secondary); text-align: center; margin: 0; }
    .sorteio-card {
      width: 100%; max-width: 440px; display: flex; flex-direction: column; align-items: center;
      gap: 1rem; padding: 1.5rem; border-radius: 16px;
      border: 2px solid var(--yellow-300, #fde68a);
      background: linear-gradient(120deg, #fefce8 0%, #fffbeb 100%);
      box-shadow: 0 4px 16px rgba(0,0,0,.08);
    }
    .sorteio-imagem { width: 100%; max-height: 160px; object-fit: cover; border-radius: 10px; }
    .sorteio-icon { font-size: 3rem; }
    .sorteio-titulo { margin: 0; font-size: 1.25rem; font-weight: 700; text-align: center; }
    .sorteio-descricao { margin: 0; color: var(--text-color-secondary); text-align: center; font-size: 0.9rem; }
    .campo-wrapper { width: 100%; display: flex; flex-direction: column; gap: 0.4rem; }
    .campo-label { font-size: 0.875rem; font-weight: 600; }
    .campo-input { width: 100%; }
    .acoes { display: flex; gap: 0.75rem; width: 100%; justify-content: space-between; }
    .sem-config { color: var(--text-color-secondary); }
  `]
})
export class SorteioStepComponent implements ISurveyStep, OnInit {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;

  onResposta: (resposta: RespostaLocal) => void = () => {};

  protected readonly config = signal<SorteioConfig | null>(null);
  protected readonly valorTexto = signal('');
  protected readonly valorNumero = signal<number | null>(null);

  ngOnInit(): void {
    if (this.ordem.objeto) {
      try {
        this.config.set(JSON.parse(this.ordem.objeto) as SorteioConfig);
      } catch {
        console.warn('SorteioStep: could not parse objeto JSON:', this.ordem.objeto);
        // Trata como string simples de fallback
        this.config.set({ titulo: this.ordem.objeto });
      }
    }
  }

  protected valorPreenchido(): boolean {
    const cfg = this.config();
    if (cfg?.tipoCampo === 'Numero') return this.valorNumero() !== null;
    return this.valorTexto().trim().length > 0;
  }

  protected confirmar(): void {
    const cfg = this.config();
    const numeroContribuinte = cfg?.tipoCampo === 'Numero'
      ? String(this.valorNumero() ?? '')
      : this.valorTexto().trim();

    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor: numeroContribuinte || null,
      nota: null,
      idPessoa: null,
      idProduto: null
    };
    this.onResposta(resposta);
  }

  protected pular(): void {
    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor: null,
      nota: null,
      idPessoa: null,
      idProduto: null
    };
    this.onResposta(resposta);
  }
}
