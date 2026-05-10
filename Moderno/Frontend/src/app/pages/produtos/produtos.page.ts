import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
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
import { ProdutosService, ProdutoDto, ProdutoUpsertDto } from '../../core/management/produtos.service';
import { TiposService, TipoDto } from '../../core/management/tipos.service';

interface ProdutoFormState {
  idProduto: number | null;
  nome: string;
  descricao: string;
  imagem: string;
  idTipo: number | null;
  ativo: boolean;
}

@Component({
  selector: 'app-produtos-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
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
  templateUrl: './produtos.page.html',
  styleUrl: './produtos.page.scss'
})
export class ProdutosPage {
  private readonly produtosService = inject(ProdutosService);
  private readonly tiposService = inject(TiposService);
  private readonly authService = inject(AuthService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly filtroNome = signal('');
  protected readonly produtos = signal<ProdutoDto[]>([]);
  protected readonly tipoOptions = signal<{ label: string; value: number | null }[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);

  protected readonly form = signal<ProdutoFormState>(this.criarFormularioInicial());

  protected readonly tituloFormulario = computed(() =>
    this.form().idProduto ? 'Editar produto' : 'Novo produto'
  );

  constructor() {
    this.carregarProdutos();
    this.carregarTipos();
  }

  protected carregarTipos(): void {
    const idFilial = this.filialId();
    if (!idFilial) return;

    this.tiposService.listarPorFilial(idFilial, 'Produto', true).subscribe({
      next: (items: TipoDto[]) => {
        const opcoes = items.map((i) => ({ label: i.nome ?? 'Tipo', value: i.idTipo }));
        this.tipoOptions.set([{ label: '(Sem tipo)', value: null }, ...opcoes]);
      },
      error: () => this.tipoOptions.set([{ label: 'Sem tipos disponíveis', value: null }])
    });
  }

  protected carregarProdutos(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial não encontrado na sessão.');
      return;
    }

    this.loading.set(true);
    this.mensagemErro.set(null);

    this.produtosService
      .listarPorFilial(idFilial, this.filtroNome())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (itens) => this.produtos.set(itens),
        error: (e: unknown) => {
          console.error('Failed to load products:', e);
          this.mensagemErro.set('Não foi possível carregar os produtos.');
        }
      });
  }

  protected selecionar(item: ProdutoDto): void {
    this.form.set({
      idProduto: item.idProduto,
      nome: item.nome ?? '',
      descricao: item.descricao ?? '',
      imagem: item.imagem ?? '',
      idTipo: item.idTipo,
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
    if (!form.nome.trim()) {
      this.mensagemErro.set('Nome é obrigatório.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload: ProdutoUpsertDto = {
      idProduto: form.idProduto ?? 0,
      idCliente,
      idFilial,
      nome: form.nome.trim().toUpperCase(),
      descricao: form.descricao.trim() || null,
      imagem: form.imagem.trim() || null,
      idTipo: form.idTipo,
      ativo: form.ativo
    };

    const req$ = form.idProduto
      ? this.produtosService.atualizar(form.idProduto, payload)
      : this.produtosService.criar(payload);

    req$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.mensagemSucesso.set('Produto salvo com sucesso.');
        this.form.set(this.criarFormularioInicial());
        this.modalVisivel.set(false);
        this.carregarProdutos();
      },
      error: (e: unknown) => {
        console.error('Failed to save product:', e);
        this.mensagemErro.set(this.extrairMensagem(e, 'Não foi possível salvar o produto.'));
      }
    });
  }

  protected inativar(idProduto: number): void {
    this.mensagemErro.set(null);
    this.produtosService.inativar(idProduto).subscribe({
      next: () => {
        this.mensagemSucesso.set('Produto inativado com sucesso.');
        this.form.set(this.criarFormularioInicial());
        this.modalVisivel.set(false);
        this.carregarProdutos();
      },
      error: (e: unknown) => {
        console.error('Failed to deactivate product:', e);
        this.mensagemErro.set('Não foi possível inativar o produto.');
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

  protected atualizarTexto(campo: keyof ProdutoFormState, valor: string): void {
    this.form.update((s) => ({ ...s, [campo]: valor }));
  }

  protected atualizarIdTipo(valor: number | null): void {
    this.form.update((s) => ({ ...s, idTipo: valor }));
  }

  protected toggleAtivo(): void {
    this.form.update((s) => ({ ...s, ativo: !s.ativo }));
  }

  protected severityPorAtivo(ativo: boolean): 'success' | 'danger' {
    return ativo ? 'success' : 'danger';
  }

  private criarFormularioInicial(): ProdutoFormState {
    return { idProduto: null, nome: '', descricao: '', imagem: '', idTipo: null, ativo: true };
  }

  private extrairMensagem(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message ?? error.error ?? fallback;
    }
    return fallback;
  }
}
