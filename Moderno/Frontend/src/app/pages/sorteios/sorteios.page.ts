import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { AuthService } from '../../core/auth/auth.service';
import { SorteiosService, SorteioDto, SorteioUpsertDto } from '../../core/management/sorteios.service';

interface SorteioFormState {
  idSorteio: number | null;
  titulo: string;
  descricao: string;
  imagem: string;
  labelCampo: string;
  tipoCampo: 'Texto' | 'Numero';
  ativo: boolean;
}

@Component({
  selector: 'app-sorteios-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    CardModule,
    ButtonModule,
    InputTextModule,
    TextareaModule,
    DialogModule,
    DropdownModule,
    TableModule,
    TagModule,
    MessageModule
  ],
  templateUrl: './sorteios.page.html',
  styleUrl: './sorteios.page.scss'
})
export class SorteiosPage {
  private readonly sorteiosService = inject(SorteiosService);
  private readonly authService = inject(AuthService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly sorteios = signal<SorteioDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);

  protected readonly tipoCampoOptions = [
    { label: 'Texto (ex: Nome)', value: 'Texto' },
    { label: 'Número (ex: CPF)', value: 'Numero' }
  ];

  protected readonly form = signal<SorteioFormState>(this.criarFormularioInicial());

  protected readonly tituloFormulario = computed(() =>
    this.form().idSorteio ? 'Editar sorteio' : 'Novo sorteio'
  );

  constructor() {
    this.carregarSorteios();
  }

  protected carregarSorteios(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial não encontrado na sessão.');
      return;
    }

    this.loading.set(true);
    this.mensagemErro.set(null);

    this.sorteiosService
      .listarPorFilial(idFilial)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (itens) => this.sorteios.set(itens),
        error: (e: unknown) => {
          console.error('Failed to load sorteios:', e);
          this.mensagemErro.set('Não foi possível carregar os sorteios.');
        }
      });
  }

  protected selecionar(item: SorteioDto): void {
    this.form.set({
      idSorteio: item.idSorteio,
      titulo: item.titulo ?? '',
      descricao: item.descricao ?? '',
      imagem: item.imagem ?? '',
      labelCampo: item.labelCampo ?? 'CPF',
      tipoCampo: (item.tipoCampo as 'Texto' | 'Numero') ?? 'Numero',
      ativo: item.ativo
    });
    this.modalVisivel.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);
  }

  protected salvar(): void {
    const form = this.form();
    const idFilial = this.filialId();
    const idCliente = this.clienteId();

    if (!idFilial || !idCliente) {
      this.mensagemErro.set('Contexto de cliente/filial não encontrado.');
      return;
    }
    if (!form.titulo.trim()) {
      this.mensagemErro.set('Título é obrigatório.');
      return;
    }
    if (!form.labelCampo.trim()) {
      this.mensagemErro.set('Label do campo de participação é obrigatório.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload: SorteioUpsertDto = {
      idSorteio: form.idSorteio ?? 0,
      idCliente,
      idFilial,
      titulo: form.titulo.trim(),
      descricao: form.descricao.trim() || null,
      imagem: form.imagem.trim() || null,
      labelCampo: form.labelCampo.trim(),
      tipoCampo: form.tipoCampo,
      ativo: form.ativo
    };

    const req$ = form.idSorteio
      ? this.sorteiosService.atualizar(form.idSorteio, payload)
      : this.sorteiosService.criar(payload);

    req$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.mensagemSucesso.set('Sorteio salvo com sucesso.');
        this.form.set(this.criarFormularioInicial());
        this.modalVisivel.set(false);
        this.carregarSorteios();
      },
      error: (e: unknown) => {
        console.error('Failed to save sorteio:', e);
        this.mensagemErro.set(this.extrairMensagem(e, 'Não foi possível salvar o sorteio.'));
      }
    });
  }

  protected inativar(idSorteio: number): void {
    this.mensagemErro.set(null);
    this.sorteiosService.inativar(idSorteio).subscribe({
      next: () => {
        this.mensagemSucesso.set('Sorteio inativado com sucesso.');
        this.form.set(this.criarFormularioInicial());
        this.modalVisivel.set(false);
        this.carregarSorteios();
      },
      error: (e: unknown) => {
        console.error('Failed to deactivate sorteio:', e);
        this.mensagemErro.set('Não foi possível inativar o sorteio.');
      }
    });
  }

  protected abrirNovoModal(): void {
    this.form.set(this.criarFormularioInicial());
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizarTexto(campo: keyof SorteioFormState, valor: string): void {
    this.form.update((s) => ({ ...s, [campo]: valor }));
  }

  protected atualizarTipoCampo(valor: 'Texto' | 'Numero'): void {
    this.form.update((s) => ({ ...s, tipoCampo: valor }));
  }

  protected toggleAtivo(): void {
    this.form.update((s) => ({ ...s, ativo: !s.ativo }));
  }

  protected severityPorAtivo(ativo: boolean): 'success' | 'danger' {
    return ativo ? 'success' : 'danger';
  }

  private criarFormularioInicial(): SorteioFormState {
    return {
      idSorteio: null,
      titulo: '',
      descricao: '',
      imagem: '',
      labelCampo: 'CPF',
      tipoCampo: 'Numero',
      ativo: true
    };
  }

  private extrairMensagem(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message ?? error.error ?? fallback;
    }
    return fallback;
  }
}
