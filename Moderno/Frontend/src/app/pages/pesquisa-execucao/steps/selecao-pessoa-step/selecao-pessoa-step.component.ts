import { Component, Input, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { AvatarModule } from 'primeng/avatar';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { PessoasService, PessoaDto } from '../../../../core/management/pessoas.service';
import { AuthService } from '../../../../core/auth/auth.service';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';

/**
 * Step de Seleção de Pessoa: exibe a lista de pessoas ativas da filial.
 * Se houver apenas 1, avança automaticamente.
 * Correspondente ao tipo 'SelecaoPessoa' do TipoStep.
 */
@Component({
  selector: 'app-selecao-pessoa-step',
  standalone: true,
  imports: [CommonModule, ButtonModule, AvatarModule, ProgressSpinnerModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      @if (carregando()) {
        <p-progressSpinner strokeWidth="4" styleClass="spinner-sm"></p-progressSpinner>
      } @else if (pessoas().length === 0) {
        <p class="sem-itens">Nenhuma pessoa disponível para seleção.</p>
        <button pButton type="button" label="Continuar mesmo assim" severity="secondary"
          (click)="confirmarSemSelecao()"></button>
      } @else {
        <div class="grid-selecao">
          @for (p of pessoas(); track p.idPessoa) {
            <button
              type="button"
              class="item-card"
              [class.selecionado]="selecionado() === p.idPessoa"
              (click)="selecionar(p)">
              <p-avatar
                [image]="fotoSrc(p)"
                [label]="!p.imgText ? iniciais(p) : undefined"
                shape="circle"
                size="xlarge"
                styleClass="avatar-pessoa">
              </p-avatar>
              <span class="item-nome">{{ p.nome }} {{ p.sobrenome }}</span>
              <span class="item-detalhe">{{ p.profissao }}</span>
            </button>
          }
        </div>

        @if (selecionado()) {
          <button pButton type="button" label="Confirmar seleção" icon="pi pi-check"
            severity="success" styleClass="p-button-rounded confirmar-btn"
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
    .grid-selecao { display: grid; grid-template-columns: repeat(auto-fill, minmax(130px, 1fr)); gap: 1rem; width: 100%; }
    .item-card {
      display: flex; flex-direction: column; align-items: center; gap: 0.5rem;
      padding: 1rem 0.5rem; border-radius: 12px; border: 2px solid transparent;
      background: var(--surface-card); cursor: pointer; transition: all 0.2s;
    }
    .item-card:hover { border-color: var(--primary-color); transform: translateY(-2px); }
    .item-card.selecionado { border-color: var(--primary-color); background: var(--primary-50); }
    .item-nome { font-weight: 600; font-size: 0.85rem; text-align: center; }
    .item-detalhe { font-size: 0.75rem; color: var(--text-color-secondary); text-align: center; }
    .confirmar-btn { margin-top: 0.5rem; }
    .sem-itens { color: var(--text-color-secondary); }
    .spinner-sm { width: 48px; height: 48px; }
  `]
})
export class SelecaoPessoaStepComponent implements ISurveyStep, OnInit {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;

  onResposta: (resposta: RespostaLocal) => void = () => {};

  private readonly pessoasService = inject(PessoasService);
  private readonly authService = inject(AuthService);

  protected readonly pessoas = signal<PessoaDto[]>([]);
  protected readonly carregando = signal(false);
  protected readonly selecionado = signal<number | null>(null);

  ngOnInit(): void {
    const idFilial = this.authService.session()?.idFilial;
    if (!idFilial) return;

    this.carregando.set(true);
    this.pessoasService
      .listarPorFilial(idFilial)
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (lista) => {
          const ativas = lista.filter((p) => p.status?.toUpperCase() === 'ATIVO');
          this.pessoas.set(ativas);

          // Auto-seleciona se houver exatamente 1 pessoa
          if (ativas.length === 1) {
            this.emitirResposta(ativas[0].idPessoa);
          }
        },
        error: (err: unknown) => console.error('Failed to load people for selecao-pessoa step:', err)
      });
  }

  protected selecionar(p: PessoaDto): void {
    this.selecionado.set(p.idPessoa);
  }

  protected confirmar(): void {
    const idPessoa = this.selecionado();
    if (!idPessoa) return;
    this.emitirResposta(idPessoa);
  }

  protected confirmarSemSelecao(): void {
    this.emitirResposta(null);
  }

  protected fotoSrc(p: PessoaDto): string | undefined {
    if (!p.imgText) return undefined;
    return p.imgText.startsWith('data:') ? p.imgText : `data:image/jpeg;base64,${p.imgText}`;
  }

  protected iniciais(p: PessoaDto): string {
    const n = (p.nome ?? '?')[0];
    const s = (p.sobrenome ?? '?')[0];
    return `${n}${s}`.toUpperCase();
  }

  private emitirResposta(idPessoa: number | null): void {
    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor: idPessoa ? String(idPessoa) : null,
      nota: null,
      idPessoa,
      idProduto: null
    };
    this.onResposta(resposta);
  }
}
