import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { InputNumberModule } from 'primeng/inputnumber';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { AuthService } from '../../core/auth/auth.service';
import { OrdemGridItemDto, OrdensService, OrdemUpsertDto } from '../../core/management/ordens.service';
import { PerguntaDto, PerguntasService } from '../../core/management/perguntas.service';

interface OrdemFormState {
  idOrdem: number | null;
  idPergunta: number | null;
  definicao: string;
  objeto: string;
  tipoAvalia: string;
  sequencia: number;
}

@Component({
  selector: 'app-ordens-page',
  standalone: true,
  imports: [CommonModule, FormsModule, CardModule, ButtonModule, DialogModule, DropdownModule, InputNumberModule, MessageModule, TableModule],
  templateUrl: './ordens.page.html',
  styleUrl: './ordens.page.scss'
})
export class OrdensPage {
  private readonly authService = inject(AuthService);
  private readonly ordensService = inject(OrdensService);
  private readonly perguntasService = inject(PerguntasService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly ordens = signal<OrdemGridItemDto[]>([]);
  protected readonly perguntas = signal<PerguntaDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly form = signal<OrdemFormState>(this.formularioInicial());
  protected readonly tituloModal = computed(() => (this.form().idOrdem ? 'Editar ordem' : 'Nova ordem'));
  protected readonly mostrarObjeto = computed(() => this.definicaoRequerObjeto(this.form().definicao));
  protected readonly mostrarTipoPesquisa = computed(() => this.definicaoRequerTipoPesquisa(this.form().definicao));

  protected readonly definicaoOptions = [
    { label: 'Boas Vindas', value: 'Boas Vindas' },
    { label: 'Selecionar Funcionario', value: 'Selecionar Funcionario' },
    { label: 'Selecionar Funcionario', value: 'Selecionar Funcionário' },
    { label: 'Avaliar Objeto', value: 'Avaliar Objeto' },
    { label: 'Indicacao', value: 'Indicacao' },
    { label: 'Indicacao', value: 'Indicação' },
    { label: 'Agradecimento', value: 'Agradecimento' },
    { label: 'Agradecimento com Premio', value: 'Agradecimento com Prémio' }
  ];

  protected readonly objetoOptions = [
    { label: 'Atendente', value: 'Atendente' },
    { label: 'Caixa', value: 'Caixa' },
    { label: 'Filial', value: 'Filial' }
  ];

  protected readonly tipoPesquisaOptions = [
    { label: 'Estrela', value: 'Estrela' },
    { label: 'Humor', value: 'Humor' },
    { label: 'Sim/nao', value: 'SimNao' }
  ];

  constructor() {
    this.carregarPerguntas();
    this.carregarOrdens();
  }

  protected carregarOrdens(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.ordens.set([]);
      return;
    }

    this.loading.set(true);
    this.ordensService
      .listarPorFilial(idFilial)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (items) => this.ordens.set(items),
        error: (error: unknown) => {
          console.error('Failed to load order configuration:', error);
          this.mensagemErro.set('Nao foi possivel carregar a configuracao da pesquisa.');
        }
      });
  }

  protected carregarPerguntas(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.perguntas.set([]);
      return;
    }

    this.perguntasService.listarPorFilial(idFilial).subscribe({
      next: (items) => this.perguntas.set(items),
      error: (error: unknown) => {
        console.error('Failed to load question options:', error);
        this.mensagemErro.set('Nao foi possivel carregar as perguntas disponiveis.');
      }
    });
  }

  protected abrirNovoModal(): void {
    this.form.set(this.formularioInicial());
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected selecionar(item: OrdemGridItemDto): void {
    this.form.set({
      idOrdem: item.idOrdem,
      idPergunta: item.idPergunta,
      definicao: item.definicao ?? '',
      objeto: item.objeto ?? '',
      tipoAvalia: item.tipoPesquisa ?? '',
      sequencia: item.ordem
    });

    this.aplicarRegraDefinicao(this.form().definicao);
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizarDefinicao(valor: string): void {
    this.form.update((state) => ({ ...state, definicao: valor }));
    this.aplicarRegraDefinicao(valor);
  }

  protected atualizarPergunta(valor: number | null): void {
    this.form.update((state) => ({ ...state, idPergunta: valor }));
  }

  protected atualizarObjeto(valor: string): void {
    this.form.update((state) => ({ ...state, objeto: valor }));
  }

  protected atualizarTipoPesquisa(valor: string): void {
    this.form.update((state) => ({ ...state, tipoAvalia: valor }));
  }

  protected atualizarSequencia(valor: number | null | undefined): void {
    this.form.update((state) => ({ ...state, sequencia: valor ?? 1 }));
  }

  protected salvar(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      return;
    }

    const form = this.form();
    if (!form.definicao || !form.idPergunta) {
      this.mensagemErro.set('Selecione definicao e texto da pergunta.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload: OrdemUpsertDto = {
      idOrdem: form.idOrdem ?? 0,
      idFilial,
      idPergunta: form.idPergunta,
      definicao: form.definicao,
      sequencia: form.sequencia,
      tipoAvalia: this.mostrarTipoPesquisa() ? form.tipoAvalia || null : null,
      objeto: this.mostrarObjeto() ? form.objeto || null : null
    };

    const request$ = form.idOrdem
      ? this.ordensService.atualizar(form.idOrdem, payload)
      : this.ordensService.criar(payload);

    request$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set(this.formularioInicial());
        this.mensagemSucesso.set('Configuracao salva com sucesso.');
        this.carregarOrdens();
      },
      error: (error: unknown) => {
        console.error('Failed to save order configuration:', error);
        this.mensagemErro.set('Nao foi possivel salvar a configuracao da pesquisa.');
      }
    });
  }

  protected removerEmEdicao(): void {
    const idOrdem = this.form().idOrdem;
    if (!idOrdem) {
      return;
    }

    this.ordensService.remover(idOrdem).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set(this.formularioInicial());
        this.mensagemSucesso.set('Configuracao removida com sucesso.');
        this.carregarOrdens();
      },
      error: (error: unknown) => {
        console.error('Failed to remove order configuration:', error);
        this.mensagemErro.set('Nao foi possivel remover a configuracao da pesquisa.');
      }
    });
  }

  private formularioInicial(): OrdemFormState {
    return {
      idOrdem: null,
      idPergunta: null,
      definicao: '',
      objeto: '',
      tipoAvalia: '',
      sequencia: 1
    };
  }

  private aplicarRegraDefinicao(definicao: string): void {
    if (this.ehIndicacao(definicao)) {
      this.form.update((state) => ({ ...state, objeto: 'Filial', tipoAvalia: 'SimNao' }));
      return;
    }

    if (this.definicaoRequerObjeto(definicao) && !this.form().objeto) {
      this.form.update((state) => ({ ...state, objeto: 'Atendente' }));
    }

    if (!this.definicaoRequerObjeto(definicao)) {
      this.form.update((state) => ({ ...state, objeto: '' }));
    }

    if (!this.definicaoRequerTipoPesquisa(definicao)) {
      this.form.update((state) => ({ ...state, tipoAvalia: '' }));
    }
  }

  private definicaoRequerObjeto(definicao: string): boolean {
    return this.ehSelecionarFuncionario(definicao) || this.ehAvaliarObjeto(definicao) || this.ehIndicacao(definicao);
  }

  private definicaoRequerTipoPesquisa(definicao: string): boolean {
    return this.ehAvaliarObjeto(definicao) || this.ehIndicacao(definicao);
  }

  private ehSelecionarFuncionario(definicao: string): boolean {
    return definicao === 'Selecionar Funcionário' || definicao === 'Selecionar Funcionario';
  }

  private ehAvaliarObjeto(definicao: string): boolean {
    return definicao === 'Avaliar Objeto';
  }

  private ehIndicacao(definicao: string): boolean {
    return definicao === 'Indicacao' || definicao === 'Indicação';
  }
}
