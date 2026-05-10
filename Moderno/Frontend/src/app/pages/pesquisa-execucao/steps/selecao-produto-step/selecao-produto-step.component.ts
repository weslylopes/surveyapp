import { Component, Input, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { AvatarModule } from 'primeng/avatar';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { ProdutosService, ProdutoDto } from '../../../../core/management/produtos.service';
import { AuthService } from '../../../../core/auth/auth.service';
import { PesquisaOrdemDto, RespostaLocal } from '../../../../core/pesquisa/pesquisa.models';
import { ISurveyStep } from '../../survey-step.factory';

/**
 * Step de Seleção de Produto: exibe a lista de produtos ativos da filial.
 * Se houver apenas 1, avança automaticamente.
 * Correspondente ao tipo 'SelecaoProduto' do TipoStep.
 */
@Component({
  selector: 'app-selecao-produto-step',
  standalone: true,
  imports: [CommonModule, ButtonModule, AvatarModule, ProgressSpinnerModule],
  template: `
    <div class="step-container">
      <div class="step-html" [innerHTML]="ordem.htmlPergunta"></div>
      <p class="step-descricao">{{ ordem.descricaoPergunta }}</p>

      @if (carregando()) {
        <p-progressSpinner strokeWidth="4" styleClass="spinner-sm"></p-progressSpinner>
      } @else if (produtos().length === 0) {
        <p class="sem-itens">Nenhum produto disponível para seleção.</p>
        <button pButton type="button" label="Continuar mesmo assim" severity="secondary"
          (click)="confirmarSemSelecao()"></button>
      } @else {
        <div class="grid-selecao">
          @for (prod of produtos(); track prod.idProduto) {
            <button
              type="button"
              class="item-card"
              [class.selecionado]="selecionado() === prod.idProduto"
              (click)="selecionar(prod)">
              @if (prod.imagem) {
                <img [src]="prod.imagem" [alt]="prod.nome ?? 'Produto'" class="produto-img" />
              } @else {
                <p-avatar [label]="(prod.nome ?? 'P')[0]" shape="circle" size="xlarge"></p-avatar>
              }
              <span class="item-nome">{{ prod.nome }}</span>
              @if (prod.descricao) {
                <span class="item-detalhe">{{ prod.descricao }}</span>
              }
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
    .grid-selecao { display: grid; grid-template-columns: repeat(auto-fill, minmax(140px, 1fr)); gap: 1rem; width: 100%; }
    .item-card {
      display: flex; flex-direction: column; align-items: center; gap: 0.5rem;
      padding: 1rem 0.5rem; border-radius: 12px; border: 2px solid transparent;
      background: var(--surface-card); cursor: pointer; transition: all 0.2s;
    }
    .item-card:hover { border-color: var(--primary-color); transform: translateY(-2px); }
    .item-card.selecionado { border-color: var(--primary-color); background: var(--primary-50); }
    .produto-img { width: 64px; height: 64px; object-fit: cover; border-radius: 8px; }
    .item-nome { font-weight: 600; font-size: 0.85rem; text-align: center; }
    .item-detalhe { font-size: 0.75rem; color: var(--text-color-secondary); text-align: center; }
    .confirmar-btn { margin-top: 0.5rem; }
    .sem-itens { color: var(--text-color-secondary); }
    .spinner-sm { width: 48px; height: 48px; }
  `]
})
export class SelecaoProdutoStepComponent implements ISurveyStep, OnInit {
  @Input({ required: true }) ordem!: PesquisaOrdemDto;

  onResposta: (resposta: RespostaLocal) => void = () => {};

  private readonly produtosService = inject(ProdutosService);
  private readonly authService = inject(AuthService);

  protected readonly produtos = signal<ProdutoDto[]>([]);
  protected readonly carregando = signal(false);
  protected readonly selecionado = signal<number | null>(null);

  ngOnInit(): void {
    const idFilial = this.authService.session()?.idFilial;
    if (!idFilial) return;

    this.carregando.set(true);
    this.produtosService
      .listarPorFilial(idFilial)
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (lista) => {
          const ativos = lista.filter((p) => p.ativo);
          this.produtos.set(ativos);

          // Auto-seleciona se houver exatamente 1 produto
          if (ativos.length === 1) {
            this.emitirResposta(ativos[0].idProduto);
          }
        },
        error: (err: unknown) => console.error('Failed to load products for selecao-produto step:', err)
      });
  }

  protected selecionar(prod: ProdutoDto): void {
    this.selecionado.set(prod.idProduto);
  }

  protected confirmar(): void {
    const idProduto = this.selecionado();
    if (!idProduto) return;
    this.emitirResposta(idProduto);
  }

  protected confirmarSemSelecao(): void {
    this.emitirResposta(null);
  }

  private emitirResposta(idProduto: number | null): void {
    const resposta: RespostaLocal = {
      idPesquisaOrdem: this.ordem.id,
      idPergunta: this.ordem.idPergunta,
      valor: idProduto ? String(idProduto) : null,
      nota: null,
      idPessoa: null,
      idProduto
    };
    this.onResposta(resposta);
  }
}
