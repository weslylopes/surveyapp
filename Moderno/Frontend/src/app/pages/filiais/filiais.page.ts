import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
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
import { TooltipModule } from 'primeng/tooltip';
import { AuthService } from '../../core/auth/auth.service';
import { ClienteDto, ClientesService } from '../../core/management/clientes.service';
import {
  FilialDto,
  FilialUpsertDto,
  FiliaisService,
  LoginAvaliacaoCreateDto,
  LoginCreatedDto
} from '../../core/management/filiais.service';

interface FilialFormState {
  idFilial: number | null;
  idCliente: number;
  razaoSocial: string;
  nomeFantasia: string;
  ramoAtividade: string;
  rg: string;
  cpfCnpj: string;
  status: string;
  cidade: string;
  estado: string;
  endereco: string;
  bairro: string;
  numero: string;
  dataCadastro: string;
  // Credenciais: preenchidas apenas em nova filial ou quando o usuário quer alterar
  novoLogin: string;
  novaSenha: string;
}

interface LoginAvaliacaoFormState {
  login: string;
  senha: string;
  confirmarSenha: string;
  idFilial: number | null;
}

@Component({
  selector: 'app-filiais-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CardModule,
    DialogModule,
    DropdownModule,
    InputTextModule,
    MessageModule,
    TableModule,
    TagModule,
    TooltipModule
  ],
  templateUrl: './filiais.page.html',
  styleUrl: './filiais.page.scss'
})
export class FiliaisPage {
  private readonly filiaisService = inject(FiliaisService);
  private readonly clientesService = inject(ClientesService);
  private readonly authService = inject(AuthService);

  protected readonly loading = signal(false);
  protected readonly loadingClientes = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalFilialVisivel = signal(false);
  protected readonly modalLoginVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly filiais = signal<FilialDto[]>([]);
  protected readonly clientesList = signal<ClienteDto[]>([]);
  protected readonly loginsGerados = signal<LoginCreatedDto[]>([]);
  protected readonly form = signal<FilialFormState>(this.formInicial(0));
  protected readonly loginForm = signal<LoginAvaliacaoFormState>(this.loginFormInicial());

  /** IdCliente ativo: vem da sessão para MATRIZ; selecionado pelo DEVELOPER */
  protected readonly clienteIdAtivo = signal<number | null>(
    this.authService.session()?.idCliente ?? null
  );

  protected readonly isDeveloper = computed(() => this.authService.isDeveloper());

  /** Opções para o dropdown de clientes (apenas DEVELOPER) */
  protected readonly clienteOptions = computed(() =>
    this.clientesList().map(c => ({
      label: c.nomeFantasia ?? c.razaoSocial ?? `Cliente ${c.idCliente}`,
      value: c.idCliente
    }))
  );

  protected readonly tituloModalFilial = computed(() =>
    this.form().idFilial ? 'Editar Filial' : 'Nova Filial'
  );
  protected readonly isEdicao = computed(() => !!this.form().idFilial);

  constructor() {
    if (this.isDeveloper()) {
      this.carregarListaClientes();
    } else {
      this.carregarFiliais();
    }
  }

  /** Carrega lista de clientes para que o DEVELOPER possa selecionar um */
  private carregarListaClientes(): void {
    this.loadingClientes.set(true);
    this.clientesService.listar()
      .pipe(finalize(() => this.loadingClientes.set(false)))
      .subscribe({
        next: (lista) => {
          this.clientesList.set(lista);
          // Se já houver um cliente selecionado (ex: DEVELOPER simulando MATRIZ), carrega as filiais
          if (this.clienteIdAtivo()) {
            this.carregarFiliais();
          }
        },
        error: (err: unknown) => {
          console.error('Failed to load clients list:', err);
          this.mensagemErro.set('Nao foi possivel carregar a lista de clientes.');
        }
      });
  }

  protected onClienteSelecionado(idCliente: number | null): void {
    this.clienteIdAtivo.set(idCliente);
    this.filiais.set([]);
    if (idCliente) {
      this.carregarFiliais();
    }
  }

  protected carregarFiliais(): void {
    const idCliente = this.clienteIdAtivo();
    if (!idCliente) {
      this.mensagemErro.set('Selecione um cliente para visualizar as filiais.');
      return;
    }

    this.loading.set(true);
    this.mensagemErro.set(null);

    this.filiaisService
      .listarPorCliente(idCliente)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (lista) => this.filiais.set(lista),
        error: (err: unknown) => {
          console.error('Failed to load filiais:', err);
          this.mensagemErro.set('Nao foi possivel carregar as filiais.');
        }
      });
  }

  protected abrirNova(): void {
    const idCliente = this.clienteIdAtivo();
    if (!idCliente) {
      this.mensagemErro.set('Selecione um cliente antes de criar uma filial.');
      return;
    }
    this.form.set(this.formInicial(idCliente));
    this.mensagemErro.set(null);
    this.modalFilialVisivel.set(true);
  }

  protected selecionar(item: FilialDto): void {
    this.form.set({
      idFilial: item.idFilial,
      idCliente: item.idCliente,
      razaoSocial: item.razaoSocial ?? '',
      nomeFantasia: item.nomeFantasia ?? '',
      ramoAtividade: item.ramoAtividade ?? '',
      rg: item.rg ?? '',
      cpfCnpj: item.cpfCnpj ?? '',
      status: item.status ?? 'ATIVO',
      cidade: item.cidade ?? '',
      estado: item.estado ?? '',
      endereco: item.endereco ?? '',
      bairro: item.bairro ?? '',
      numero: item.numero ?? '',
      // Preserva a data de cadastro original
      dataCadastro: item.dataCadastro,
      // Credenciais em branco na edicao — so altera se o usuario preencher
      novoLogin: '',
      novaSenha: ''
    });
    this.mensagemErro.set(null);
    this.modalFilialVisivel.set(true);
  }

  protected fecharModalFilial(): void {
    this.modalFilialVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizarForm(campo: keyof FilialFormState, valor: string): void {
    this.form.update(f => ({ ...f, [campo]: valor }));
  }

  protected salvarFilial(): void {
    const f = this.form();
    if (!f.razaoSocial.trim()) {
      this.mensagemErro.set('Razao Social e obrigatoria.');
      return;
    }
    if (!f.rg.trim()) {
      this.mensagemErro.set('RG e obrigatorio.');
      return;
    }
    if (!f.idFilial && !f.novoLogin.trim()) {
      this.mensagemErro.set('Login e obrigatorio para nova filial.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);

    const dto: FilialUpsertDto = {
      idFilial: f.idFilial ?? 0,
      idCliente: f.idCliente,
      razaoSocial: f.razaoSocial.trim().toUpperCase(),
      nomeFantasia: f.nomeFantasia.trim().toUpperCase() || null,
      ramoAtividade: f.ramoAtividade.trim().toUpperCase() || null,
      // Credenciais: envia apenas se o usuario preencheu (preserva existente na edicao)
      login: f.novoLogin.trim() || null,
      senha: f.novaSenha.trim() || null,
      cpfCnpj: f.cpfCnpj.trim() || null,
      // Preserva a data de cadastro original na edicao; usa data atual para novos registros
      dataCadastro: f.dataCadastro || new Date().toISOString(),
      status: f.status || 'ATIVO',
      cidade: f.cidade.trim().toUpperCase() || null,
      estado: f.estado.trim().toUpperCase() || null,
      endereco: f.endereco.trim().toUpperCase() || null,
      bairro: f.bairro.trim().toUpperCase() || null,
      numero: f.numero.trim() || null,
      rg: f.rg.trim() || null,
      fonte: null,
      loopImport: null,
      loopExport: null,
      timeImport: null,
      timeExport: null,
      terminal: null
    };

    const req$ = f.idFilial
      ? this.filiaisService.atualizar(f.idFilial, dto)
      : this.filiaisService.criar(dto);

    req$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.mensagemSucesso.set('Filial salva com sucesso.');
        this.modalFilialVisivel.set(false);
        this.carregarFiliais();
      },
      error: (err: unknown) => {
        console.error('Failed to save filial:', err);
        this.mensagemErro.set('Nao foi possivel salvar a filial.');
      }
    });
  }

  // Gestão de logins de avaliação
  protected abrirModalLogin(filial: FilialDto): void {
    this.loginForm.set({ ...this.loginFormInicial(), idFilial: filial.idFilial });
    this.mensagemErro.set(null);
    this.loginsGerados.set([]);
    this.modalLoginVisivel.set(true);
  }

  protected fecharModalLogin(): void {
    this.modalLoginVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizarLoginForm(campo: keyof LoginAvaliacaoFormState, valor: string): void {
    this.loginForm.update(f => ({ ...f, [campo]: valor }));
  }

  protected criarLoginAvaliacao(): void {
    const f = this.loginForm();
    const idCliente = this.clienteIdAtivo();

    if (!idCliente) {
      this.mensagemErro.set('Contexto de cliente nao encontrado.');
      return;
    }
    if (!f.login.trim()) {
      this.mensagemErro.set('Login e obrigatorio.');
      return;
    }
    if (!f.senha.trim() || !f.confirmarSenha.trim()) {
      this.mensagemErro.set('Senha e confirmacao sao obrigatorias.');
      return;
    }
    if (f.senha !== f.confirmarSenha) {
      this.mensagemErro.set('Senha e confirmacao nao conferem.');
      return;
    }
    if (!f.idFilial) {
      this.mensagemErro.set('Filial nao identificada.');
      return;
    }

    const dto: LoginAvaliacaoCreateDto = {
      login: f.login.trim(),
      senha: f.senha,
      confirmarSenha: f.confirmarSenha,
      idFilial: f.idFilial,
      idCliente
    };

    this.salvando.set(true);
    this.mensagemErro.set(null);

    this.filiaisService
      .criarLoginAvaliacao(dto)
      .pipe(finalize(() => this.salvando.set(false)))
      .subscribe({
        next: (created) => {
          this.loginsGerados.update(l => [created, ...l]);
          this.loginForm.update(lf => ({ ...lf, login: '', senha: '', confirmarSenha: '' }));
          this.mensagemSucesso.set(`Login "${created.loginNome}" criado com sucesso.`);
        },
        error: (err: unknown) => {
          console.error('Failed to create evaluation login:', err);
          this.mensagemErro.set('Nao foi possivel criar o login de avaliacao.');
        }
      });
  }

  protected severityStatus(status: string | null): 'success' | 'danger' {
    return status?.toUpperCase() === 'ATIVO' ? 'success' : 'danger';
  }

  private formInicial(idCliente: number): FilialFormState {
    return {
      idFilial: null,
      idCliente,
      razaoSocial: '',
      nomeFantasia: '',
      ramoAtividade: '',
      rg: '',
      cpfCnpj: '',
      status: 'ATIVO',
      cidade: '',
      estado: '',
      endereco: '',
      bairro: '',
      numero: '',
      dataCadastro: '',
      novoLogin: '',
      novaSenha: ''
    };
  }

  private loginFormInicial(): LoginAvaliacaoFormState {
    return { login: '', senha: '', confirmarSenha: '', idFilial: null };
  }
}
