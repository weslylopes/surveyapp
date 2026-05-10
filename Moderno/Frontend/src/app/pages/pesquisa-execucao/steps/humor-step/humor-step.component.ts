import { Component, Input, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { AvatarModule } from 'primeng/avatar';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { FuncionariosService, FuncionarioDto } from '../../../../core/management/funcionarios.service';
import { AuthService } from '../../../../core/auth/auth.service';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';
import { inject } from '@angular/core';

/**
 * Step de Humor: exibe a lista de funcionários para o avaliador escolher
 * quem o atendeu. O IdFuncionario selecionado é registrado na resposta.
 * Correspondente ao tipo 'Humor' do legado.
 */
@Component({
  selector: 'app-humor-step',
  standalone: true,
  imports: [CommonModule, ButtonModule, CardModule, AvatarModule, ProgressSpinnerModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      @if (carregando()) {
        <p-progressSpinner strokeWidth="4" styleClass="spinner-sm"></p-progressSpinner>
      } @else if (funcionarios().length === 0) {
        <p class="sem-funcionarios">Nenhum funcionário disponível para avaliação.</p>
      } @else {
        <div class="funcionarios-grid">
          @for (func of funcionarios(); track func.idFuncionario) {
            <button
              type="button"
              class="funcionario-card"
              [class.selecionado]="selecionado() === func.idFuncionario"
              (click)="selecionar(func)">
              <p-avatar
                [label]="iniciais(func)"
                shape="circle"
                size="xlarge"
                styleClass="avatar-func">
              </p-avatar>
              <span class="func-nome">{{ func.nome }} {{ func.sobrenome }}</span>
              <span class="func-funcao">{{ func.funcao }}</span>
            </button>
          }
        </div>

        @if (selecionado()) {
          <button
            pButton
            type="button"
            label="Confirmar seleção"
            icon="pi pi-check"
            severity="success"
            styleClass="p-button-rounded confirmar-btn"
            (click)="confirmar()">
          </button>
        }
      }
    </div>
  `,
  styles: [`
    .step-container { display: flex; flex-direction: column; gap: 1.5rem; align-items: center; padding: 1rem; }
    .step-html { font-size: 1.2rem; text-align: center; }
    .step-descricao { color: var(--text-color-secondary); text-align: center; margin: 0; }
    .funcionarios-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(130px, 1fr)); gap: 1rem; width: 100%; }
    .funcionario-card {
      display: flex; flex-direction: column; align-items: center; gap: 0.5rem;
      padding: 1rem 0.5rem; border-radius: 12px; border: 2px solid transparent;
      background: var(--surface-card); cursor: pointer; transition: all 0.2s;
    }
    .funcionario-card:hover { border-color: var(--primary-color); transform: translateY(-2px); }
    .funcionario-card.selecionado { border-color: var(--primary-color); background: var(--primary-50); }
    .func-nome { font-weight: 600; font-size: 0.85rem; text-align: center; }
    .func-funcao { font-size: 0.75rem; color: var(--text-color-secondary); text-align: center; }
    .confirmar-btn { margin-top: 0.5rem; }
    .sem-funcionarios { color: var(--text-color-secondary); }
    .spinner-sm { width: 48px; height: 48px; }
  `]
})
export class HumorStepComponent implements ISurveyStep, OnInit {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;

  onResposta: (resposta: RespostaLocal) => void = () => {};

  private readonly funcionariosService = inject(FuncionariosService);
  private readonly authService = inject(AuthService);

  protected readonly funcionarios = signal<FuncionarioDto[]>([]);
  protected readonly carregando = signal(false);
  protected readonly selecionado = signal<number | null>(null);

  ngOnInit(): void {
    const idFilial = this.authService.session()?.idFilial;
    if (!idFilial) return;

    this.carregando.set(true);
    this.funcionariosService
      .listarPorFilial(idFilial)
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (lista) => this.funcionarios.set(lista.filter(f => f.status?.toUpperCase() === 'ATIVO')),
        error: (err: unknown) => console.error('Failed to load employees for humor step:', err)
      });
  }

  protected selecionar(func: FuncionarioDto): void {
    this.selecionado.set(func.idFuncionario);
  }

  protected confirmar(): void {
    const idPessoa = this.selecionado();
    if (!idPessoa) return;

    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor: String(idPessoa),
      nota: null,
      idPessoa,
      idProduto: null
    };
    this.onResposta(resposta);
  }

  protected iniciais(func: FuncionarioDto): string {
    const n = (func.nome ?? '?')[0];
    const s = (func.sobrenome ?? '?')[0];
    return `${n}${s}`.toUpperCase();
  }
}
