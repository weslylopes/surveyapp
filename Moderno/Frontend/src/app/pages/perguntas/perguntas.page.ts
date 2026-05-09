import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { InputTextarea } from 'primeng/inputtextarea';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { AuthService } from '../../core/auth/auth.service';
import { PerguntaDto, PerguntaUpsertDto, PerguntasService } from '../../core/management/perguntas.service';

interface PerguntaFormState {
  idPergunta: number | null;
  descricao: string;
}

@Component({
  selector: 'app-perguntas-page',
  standalone: true,
  imports: [CommonModule, FormsModule, CardModule, ButtonModule, DialogModule, InputTextarea, MessageModule, TableModule],
  templateUrl: './perguntas.page.html',
  styleUrl: './perguntas.page.scss'
})
export class PerguntasPage {
  private readonly authService = inject(AuthService);
  private readonly perguntasService = inject(PerguntasService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly perguntas = signal<PerguntaDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly form = signal<PerguntaFormState>({ idPergunta: null, descricao: '' });
  protected readonly tituloModal = computed(() => (this.form().idPergunta ? 'Editar pergunta' : 'Nova pergunta'));

  constructor() {
    this.carregarPerguntas();
  }

  protected carregarPerguntas(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.perguntas.set([]);
      return;
    }

    this.loading.set(true);
    this.perguntasService
      .listarPorFilial(idFilial)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (items) => this.perguntas.set(items),
        error: (error: unknown) => {
          console.error('Failed to load questions:', error);
          this.mensagemErro.set('Nao foi possivel carregar as perguntas.');
        }
      });
  }

  protected abrirNovoModal(): void {
    this.form.set({ idPergunta: null, descricao: '' });
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected selecionar(item: PerguntaDto): void {
    this.form.set({ idPergunta: item.idPergunta, descricao: item.descricao ?? '' });
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizarDescricao(valor: string): void {
    this.form.update((state) => ({ ...state, descricao: valor }));
  }

  protected salvar(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      return;
    }

    if (!this.form().descricao.trim()) {
      this.mensagemErro.set('Informe a descricao da pergunta.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload: PerguntaUpsertDto = {
      idPergunta: this.form().idPergunta ?? 0,
      idFilial,
      html: '',
      descricao: this.form().descricao.trim()
    };

    const request$ = this.form().idPergunta
      ? this.perguntasService.atualizar(this.form().idPergunta!, payload)
      : this.perguntasService.criar(payload);

    request$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set({ idPergunta: null, descricao: '' });
        this.mensagemSucesso.set('Pergunta salva com sucesso.');
        this.carregarPerguntas();
      },
      error: (error: unknown) => {
        console.error('Failed to save question:', error);
        this.mensagemErro.set('Nao foi possivel salvar a pergunta.');
      }
    });
  }

  protected removerEmEdicao(): void {
    const idPergunta = this.form().idPergunta;
    if (!idPergunta) {
      return;
    }

    this.perguntasService.remover(idPergunta).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set({ idPergunta: null, descricao: '' });
        this.mensagemSucesso.set('Pergunta removida com sucesso.');
        this.carregarPerguntas();
      },
      error: (error: unknown) => {
        console.error('Failed to remove question:', error);
        this.mensagemErro.set('Nao foi possivel remover a pergunta.');
      }
    });
  }
}
