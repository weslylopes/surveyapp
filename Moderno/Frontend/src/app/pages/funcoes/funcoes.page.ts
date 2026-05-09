import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { AuthService } from '../../core/auth/auth.service';
import { FuncaoDto, FuncaoUpsertDto, FuncoesService } from '../../core/management/funcoes.service';

interface FuncaoFormState {
  idFuncao: number | null;
  nome: string;
}

@Component({
  selector: 'app-funcoes-page',
  standalone: true,
  imports: [CommonModule, FormsModule, CardModule, ButtonModule, DialogModule, InputTextModule, MessageModule, TableModule, TagModule],
  templateUrl: './funcoes.page.html',
  styleUrl: './funcoes.page.scss'
})
export class FuncoesPage {
  private readonly authService = inject(AuthService);
  private readonly funcoesService = inject(FuncoesService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly funcoes = signal<FuncaoDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);
  protected readonly form = signal<FuncaoFormState>({ idFuncao: null, nome: '' });
  protected readonly tituloModal = computed(() => (this.form().idFuncao ? 'Editar funcao' : 'Nova funcao'));

  constructor() {
    this.carregarFuncoes();
  }

  protected carregarFuncoes(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.funcoes.set([]);
      return;
    }

    this.loading.set(true);
    this.funcoesService
      .listarPorFilial(idFilial, false)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (items) => this.funcoes.set(items),
        error: (error: unknown) => {
          console.error('Failed to load roles:', error);
          this.mensagemErro.set('Nao foi possivel carregar as funcoes.');
        }
      });
  }

  protected abrirNovoModal(): void {
    this.form.set({ idFuncao: null, nome: '' });
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected selecionar(item: FuncaoDto): void {
    this.form.set({ idFuncao: item.idFuncao, nome: item.nome ?? '' });
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizarNome(valor: string): void {
    this.form.update((state) => ({ ...state, nome: valor }));
  }

  protected salvar(): void {
    if (!this.form().nome.trim()) {
      this.mensagemErro.set('Informe o nome da funcao.');
      return;
    }

    const idFilial = this.filialId();
    const idCliente = this.clienteId();
    if (!idFilial || !idCliente) {
      this.mensagemErro.set('Contexto de cliente/filial nao encontrado na sessao. Efetue novo login.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload: FuncaoUpsertDto = {
      idFuncao: this.form().idFuncao ?? 0,
      idCliente,
      idFilial,
      nome: this.form().nome.trim().toUpperCase(),
      inativo: false
    };

    const request$ = this.form().idFuncao
      ? this.funcoesService.atualizar(this.form().idFuncao!, payload)
      : this.funcoesService.criar(payload);

    request$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set({ idFuncao: null, nome: '' });
        this.mensagemSucesso.set('Funcao salva com sucesso.');
        this.carregarFuncoes();
      },
      error: (error: unknown) => {
        console.error('Failed to save role:', error);
        this.mensagemErro.set('Nao foi possivel salvar a funcao.');
      }
    });
  }

  protected inativarEmEdicao(): void {
    const idFuncao = this.form().idFuncao;
    if (!idFuncao) {
      return;
    }

    this.funcoesService.inativar(idFuncao).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set({ idFuncao: null, nome: '' });
        this.mensagemSucesso.set('Funcao inativada com sucesso.');
        this.carregarFuncoes();
      },
      error: (error: unknown) => {
        console.error('Failed to deactivate role:', error);
        this.mensagemErro.set('Nao foi possivel inativar a funcao.');
      }
    });
  }

  protected severity(item: FuncaoDto): 'success' | 'danger' {
    return item.inativo ? 'danger' : 'success';
  }
}
