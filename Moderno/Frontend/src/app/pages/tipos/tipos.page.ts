import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { AuthService } from '../../core/auth/auth.service';
import { TipoDto, TipoUpsertDto, TiposService } from '../../core/management/tipos.service';

interface TipoFormState {
  idTipo: number | null;
  nome: string;
  contexto: 'Pessoa' | 'Produto' | 'Ambos';
  ativo: boolean;
}

@Component({
  selector: 'app-tipos-page',
  standalone: true,
  imports: [CommonModule, FormsModule, CardModule, ButtonModule, DialogModule, DropdownModule, InputTextModule, MessageModule, TableModule, TagModule],
  templateUrl: './tipos.page.html',
  styleUrl: './tipos.page.scss'
})
export class TiposPage {
  private readonly authService = inject(AuthService);
  private readonly tiposService = inject(TiposService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly tipos = signal<TipoDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);
  protected readonly contextoOptions = [
    { label: 'Pessoa', value: 'Pessoa' },
    { label: 'Produto', value: 'Produto' },
    { label: 'Ambos', value: 'Ambos' }
  ];

  protected readonly form = signal<TipoFormState>(this.criarFormularioInicial());
  protected readonly tituloModal = computed(() => (this.form().idTipo ? 'Editar tipo' : 'Novo tipo'));

  constructor() {
    this.carregarTipos();
  }

  protected carregarTipos(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.tipos.set([]);
      return;
    }

    this.loading.set(true);
    this.tiposService
      .listarPorFilial(idFilial, undefined, false)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (items) => this.tipos.set(items),
        error: (error: unknown) => {
          console.error('Failed to load tipos:', error);
          this.mensagemErro.set('Nao foi possivel carregar os tipos.');
        }
      });
  }

  protected abrirNovoModal(): void {
    this.form.set(this.criarFormularioInicial());
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected selecionar(item: TipoDto): void {
    this.form.set({
      idTipo: item.idTipo,
      nome: item.nome ?? '',
      contexto: (item.contexto as 'Pessoa' | 'Produto' | 'Ambos') ?? 'Pessoa',
      ativo: item.ativo
    });
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected salvar(): void {
    const form = this.form();
    const idFilial = this.filialId();
    const idCliente = this.clienteId();
    if (!idFilial || !idCliente) {
      this.mensagemErro.set('Contexto de cliente/filial nao encontrado na sessao. Efetue novo login.');
      return;
    }

    if (!form.nome.trim()) {
      this.mensagemErro.set('Informe o nome do tipo.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload: TipoUpsertDto = {
      idTipo: form.idTipo ?? 0,
      idCliente,
      idFilial,
      nome: form.nome.trim().toUpperCase(),
      contexto: form.contexto,
      ativo: form.ativo
    };

    const request$ = form.idTipo
      ? this.tiposService.atualizar(form.idTipo, payload)
      : this.tiposService.criar(payload);

    request$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set(this.criarFormularioInicial());
        this.mensagemSucesso.set('Tipo salvo com sucesso.');
        this.carregarTipos();
      },
      error: (error: unknown) => {
        console.error('Failed to save type:', error);
        this.mensagemErro.set('Nao foi possivel salvar o tipo.');
      }
    });
  }

  protected inativarEmEdicao(): void {
    const idTipo = this.form().idTipo;
    if (!idTipo) {
      return;
    }

    this.tiposService.inativar(idTipo).subscribe({
      next: () => {
        this.modalVisivel.set(false);
        this.form.set(this.criarFormularioInicial());
        this.mensagemSucesso.set('Tipo inativado com sucesso.');
        this.carregarTipos();
      },
      error: (error: unknown) => {
        console.error('Failed to deactivate type:', error);
        this.mensagemErro.set('Nao foi possivel inativar o tipo.');
      }
    });
  }

  protected severity(item: TipoDto): 'success' | 'danger' {
    return item.ativo ? 'success' : 'danger';
  }

  protected atualizarNome(valor: string): void {
    this.form.update((state) => ({ ...state, nome: valor }));
  }

  protected atualizarContexto(valor: 'Pessoa' | 'Produto' | 'Ambos'): void {
    this.form.update((state) => ({ ...state, contexto: valor }));
  }

  protected atualizarAtivo(valor: boolean): void {
    this.form.update((state) => ({ ...state, ativo: valor }));
  }

  private criarFormularioInicial(): TipoFormState {
    return {
      idTipo: null,
      nome: '',
      contexto: 'Pessoa',
      ativo: true
    };
  }
}