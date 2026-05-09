import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { TooltipModule } from 'primeng/tooltip';
import { ClienteDto, ClienteUpsertDto, ClientesService } from '../../core/management/clientes.service';

interface ClienteFormState {
  idCliente: number | null;
  razaoSocial: string;
  nomeFantasia: string;
  ramoAtividade: string;
  login: string;
  senha: string;
  cpfCnpj: string;
  status: string;
  cidade: string;
  estado: string;
  endereco: string;
  bairro: string;
  dataCadastro: string;
  rg: string;
  ipServidor: string;
  porta: string;
}

@Component({
  selector: 'app-clientes-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CardModule,
    DialogModule,
    InputTextModule,
    MessageModule,
    TableModule,
    TagModule,
    TooltipModule
  ],
  templateUrl: './clientes.page.html',
  styleUrl: './clientes.page.scss'
})
export class ClientesPage {
  private readonly clientesService = inject(ClientesService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly clientes = signal<ClienteDto[]>([]);
  protected readonly form = signal<ClienteFormState>(this.formInicial());

  protected readonly tituloModal = computed(() =>
    this.form().idCliente ? 'Editar Cliente' : 'Novo Cliente'
  );
  protected readonly isEdicao = computed(() => !!this.form().idCliente);

  constructor() {
    this.carregarClientes();
  }

  protected carregarClientes(): void {
    this.loading.set(true);
    this.mensagemErro.set(null);

    this.clientesService
      .listar()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (lista) => this.clientes.set(lista),
        error: (err: unknown) => {
          console.error('Failed to load clients:', err);
          this.mensagemErro.set('Nao foi possivel carregar os clientes.');
        }
      });
  }

  protected abrirNovo(): void {
    this.form.set(this.formInicial());
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected selecionar(item: ClienteDto): void {
    this.form.set({
      idCliente: item.idCliente,
      razaoSocial: item.razaoSocial ?? '',
      nomeFantasia: item.nomeFantasia ?? '',
      ramoAtividade: item.ramoAtividade ?? '',
      login: item.login ?? '',
      senha: '',
      cpfCnpj: item.cpfCnpj ?? '',
      status: item.status ?? 'ATIVO',
      cidade: item.cidade ?? '',
      estado: item.estado ?? '',
      endereco: item.endereco ?? '',
      bairro: item.bairro ?? '',
      dataCadastro: item.dataCadastro,
      rg: item.rg ?? '',
      ipServidor: item.ipServidor ?? '',
      porta: item.porta ?? ''
    });
    this.mensagemErro.set(null);
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected atualizar(campo: keyof ClienteFormState, valor: string): void {
    this.form.update(f => ({ ...f, [campo]: valor }));
  }

  protected salvar(): void {
    const f = this.form();
    if (!f.razaoSocial.trim()) {
      this.mensagemErro.set('Razao Social e obrigatoria.');
      return;
    }
    if (!f.login.trim()) {
      this.mensagemErro.set('Login e obrigatorio.');
      return;
    }
    if (!f.idCliente && !f.senha.trim()) {
      this.mensagemErro.set('Senha e obrigatoria para novo cliente.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);

    const dto: ClienteUpsertDto = {
      idCliente: f.idCliente ?? 0,
      razaoSocial: f.razaoSocial.trim().toUpperCase(),
      nomeFantasia: f.nomeFantasia.trim().toUpperCase() || null,
      ramoAtividade: f.ramoAtividade.trim().toUpperCase() || null,
      login: f.login.trim() || null,
      senha: f.senha.trim() || null,
      cpfCnpj: f.cpfCnpj.trim() || null,
      // Preserva a data de cadastro original na edição; usa data atual para novos registros
      dataCadastro: f.dataCadastro || new Date().toISOString(),
      status: f.status || 'ATIVO',
      foto: null,
      cidade: f.cidade.trim().toUpperCase() || null,
      estado: f.estado.trim().toUpperCase() || null,
      endereco: f.endereco.trim().toUpperCase() || null,
      bairro: f.bairro.trim().toUpperCase() || null,
      rg: f.rg.trim() || null,
      ipServidor: f.ipServidor.trim() || null,
      porta: f.porta.trim() || null
    };

    const req$ = f.idCliente
      ? this.clientesService.atualizar(f.idCliente, dto)
      : this.clientesService.criar(dto);

    req$.pipe(finalize(() => this.salvando.set(false))).subscribe({
      next: () => {
        this.mensagemSucesso.set('Cliente salvo com sucesso.');
        this.modalVisivel.set(false);
        this.carregarClientes();
      },
      error: (err: unknown) => {
        console.error('Failed to save client:', err);
        this.mensagemErro.set('Nao foi possivel salvar o cliente.');
      }
    });
  }

  protected severityStatus(status: string | null): 'success' | 'danger' {
    return status?.toUpperCase() === 'ATIVO' ? 'success' : 'danger';
  }

  private formInicial(): ClienteFormState {
    return {
      idCliente: null,
      razaoSocial: '',
      nomeFantasia: '',
      ramoAtividade: '',
      login: '',
      senha: '',
      cpfCnpj: '',
      status: 'ATIVO',
      cidade: '',
      estado: '',
      endereco: '',
      bairro: '',
      dataCadastro: '',
      rg: '',
      ipServidor: '',
      porta: ''
    };
  }
}
