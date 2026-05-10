import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DatePickerModule } from 'primeng/datepicker';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { AuthService } from '../../core/auth/auth.service';
import { TiposService, TipoDto } from '../../core/management/tipos.service';
import { PessoasService, PessoaDto, PessoaUpsertDto } from '../../core/management/pessoas.service';

interface PessoaFormState {
  idPessoa: number | null;
  nome: string;
  sobrenome: string;
  dataNascimento: Date | null;
  status: 'ATIVO' | 'INATIVO';
  rg: string;
  cpf: string;
  endereco: string;
  bairro: string;
  estado: string;
  cidade: string;
  profissao: string;
  idTipo: number | null;
  horaEntrada: number;
  minutoEntrada: number;
  horaSaida: number;
  minutoSaida: number;
  foto: string;
  imgText: string;
}

@Component({
  selector: 'app-pessoas-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CardModule,
    ButtonModule,
    InputTextModule,
    DatePickerModule,
    DialogModule,
    DropdownModule,
    InputNumberModule,
    TableModule,
    TagModule,
    MessageModule
  ],
  templateUrl: './pessoas.page.html',
  styleUrl: './pessoas.page.scss'
})
export class PessoasPage {
  private readonly pessoasService = inject(PessoasService);
  private readonly tiposService = inject(TiposService);
  private readonly authService = inject(AuthService);
  private readonly imageMaxDimension = 720;
  private readonly imageJpegQuality = 0.8;
  private readonly imageMaxBytes = 300 * 1024;

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly fotoPreview = signal<string | null>(null);
  protected readonly filtroNome = signal('');
  protected readonly pessoas = signal<PessoaDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);

  protected readonly statusOptions = [
    { label: 'Ativo', value: 'ATIVO' },
    { label: 'Inativo', value: 'INATIVO' }
  ];

  protected readonly tipoOptions = signal<{ label: string; value: number | null }[]>([]);

  protected readonly form = signal<PessoaFormState>(this.criarFormularioInicial());

  protected readonly tituloFormulario = computed(() =>
    this.form().idPessoa ? 'Editar pessoa' : 'Nova pessoa'
  );

  constructor() {
    this.carregarPessoas();
    this.carregarTipos();
  }

  protected carregarTipos(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      return;
    }

    this.tiposService.listarPorFilial(idFilial, 'Pessoa', true).subscribe({
      next: (items: TipoDto[]) => {
        this.tipoOptions.set(
          items.map((item) => ({
            label: item.nome ?? 'Tipo',
            value: item.idTipo
          }))
        );
      },
      error: (error: unknown) => {
        console.error('Failed to load tipos for people:', error);
        this.tipoOptions.set([{ label: 'Sem tipos disponiveis', value: null }]);
      }
    });
  }

  protected carregarPessoas(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.pessoas.set([]);
      return;
    }

    this.loading.set(true);
    this.mensagemErro.set(null);

    this.pessoasService
      .listarPorFilial(idFilial, this.filtroNome())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (itens) => this.pessoas.set(itens),
        error: (error: unknown) => {
          console.error('Failed to load people:', error);
          this.mensagemErro.set('Nao foi possivel carregar as pessoas.');
        }
      });
  }

  protected salvar(): void {
    const form = this.form();
    const idFilial = this.filialId();
    const idCliente = this.clienteId();
    if (!idFilial || !idCliente) {
      this.mensagemErro.set('Contexto de cliente/filial nao encontrado na sessao. Efetue novo login.');
      return;
    }

    if (!form.nome.trim() || !form.sobrenome.trim()) {
      this.mensagemErro.set('Nome e sobrenome sao obrigatorios.');
      return;
    }

    if (!form.dataNascimento) {
      this.mensagemErro.set('Informe a data de nascimento.');
      return;
    }

    if (!form.foto.trim()) {
      this.mensagemErro.set('Campo foto nao pode ser vazio.');
      return;
    }

    if (!form.imgText.trim()) {
      this.mensagemErro.set('Selecione uma foto para gerar o Base64 da pessoa.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload = this.mapearPayload(form, idCliente, idFilial);
    const requisicao$ = form.idPessoa
      ? this.pessoasService.atualizar(form.idPessoa, payload)
      : this.pessoasService.criar(payload);

    requisicao$
      .pipe(finalize(() => this.salvando.set(false)))
      .subscribe({
        next: () => {
          this.mensagemSucesso.set('Pessoa salva com sucesso.');
          this.form.set(this.criarFormularioInicial());
          this.modalVisivel.set(false);
          this.carregarPessoas();
        },
        error: (error: unknown) => {
          console.error('Failed to save person:', error);
          this.mensagemErro.set(this.extrairMensagemErro(error, 'Nao foi possivel salvar a pessoa.'));
        }
      });
  }

  protected selecionar(item: PessoaDto): void {
    const entrada = this.normalizarHorario(item.horaEntrada);
    const saida = this.normalizarHorario(item.horaSaida);

    this.form.set({
      idPessoa: item.idPessoa,
      nome: item.nome ?? '',
      sobrenome: item.sobrenome ?? '',
      dataNascimento: item.dataNascimento ? new Date(item.dataNascimento) : null,
      status: (item.status as 'ATIVO' | 'INATIVO') ?? 'ATIVO',
      rg: item.rg ?? '',
      cpf: item.cpf ?? '',
      endereco: item.endereco ?? '',
      bairro: item.bairro ?? '',
      estado: item.estado ?? '',
      cidade: item.cidade ?? '',
      profissao: item.profissao ?? '',
      idTipo: item.idTipo,
      horaEntrada: entrada.hora,
      minutoEntrada: entrada.minuto,
      horaSaida: saida.hora,
      minutoSaida: saida.minuto,
      foto: item.foto ?? '',
      imgText: item.imgText ?? ''
    });

    this.fotoPreview.set(this.montarPreviewImagem(item.imgText));
    this.modalVisivel.set(true);
    this.mensagemSucesso.set(null);
    this.mensagemErro.set(null);
  }

  protected selecionarFoto(event: Event): void {
    const input = event.target as HTMLInputElement | null;
    const arquivo = input?.files?.[0];

    if (!arquivo) {
      return;
    }

    const reader = new FileReader();
    reader.onload = () => {
      const base64 = typeof reader.result === 'string' ? reader.result : '';
      const compactado = this.comprimirImagem(base64);
      this.form.update((estadoAtual) => ({
        ...estadoAtual,
        foto: arquivo.name,
        imgText: compactado
      }));
      this.fotoPreview.set(this.montarPreviewImagem(compactado));
    };

    reader.readAsDataURL(arquivo);
  }

  protected inativar(idPessoa: number): void {
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    this.pessoasService.inativar(idPessoa).subscribe({
      next: () => {
        this.mensagemSucesso.set('Pessoa inativada com sucesso.');
        if (this.form().idPessoa === idPessoa) {
          this.form.set(this.criarFormularioInicial());
        }
        this.carregarPessoas();
      },
      error: (error: unknown) => {
        console.error('Failed to deactivate person:', error);
        this.mensagemErro.set('Nao foi possivel inativar a pessoa.');
      }
    });
  }

  protected novo(): void {
    this.form.set(this.criarFormularioInicial());
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);
  }

  protected abrirNovoModal(): void {
    this.novo();
    this.modalVisivel.set(true);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
    this.fotoPreview.set(null);
  }

  private criarFormularioInicial(): PessoaFormState {
    return {
      idPessoa: null,
      nome: '',
      sobrenome: '',
      dataNascimento: null,
      status: 'ATIVO',
      rg: '',
      cpf: '',
      endereco: '',
      bairro: '',
      estado: '',
      cidade: '',
      profissao: '',
      idTipo: null,
      horaEntrada: 8,
      minutoEntrada: 0,
      horaSaida: 18,
      minutoSaida: 0,
      foto: '',
      imgText: ''
    };
  }

  protected atualizarTexto(campo: keyof PessoaFormState, valor: string): void {
    this.form.update((estadoAtual) => ({ ...estadoAtual, [campo]: valor }));
  }

  protected atualizarNumero(campo: keyof PessoaFormState, valor: number | null): void {
    this.form.update((estadoAtual) => ({ ...estadoAtual, [campo]: valor ?? 0 }));
  }

  protected atualizarData(valor: Date | null): void {
    this.form.update((estadoAtual) => ({ ...estadoAtual, dataNascimento: valor }));
  }

  protected severityPorStatus(status: string | null | undefined): 'success' | 'danger' {
    return status === 'ATIVO' ? 'success' : 'danger';
  }

  private mapearPayload(form: PessoaFormState, idCliente: number, idFilial: number): PessoaUpsertDto {
    return {
      idPessoa: form.idPessoa ?? 0,
      idCliente,
      idFilial,
      nome: form.nome.trim().toUpperCase(),
      sobrenome: form.sobrenome.trim().toUpperCase(),
      profissao: form.profissao.trim().toUpperCase(),
      endereco: form.endereco.trim().toUpperCase(),
      bairro: form.bairro.trim().toUpperCase(),
      cidade: form.cidade.trim().toUpperCase(),
      rg: form.rg.trim().toUpperCase(),
      cpf: form.cpf.trim().toUpperCase(),
      dataNascimento: form.dataNascimento?.toISOString() ?? new Date().toISOString(),
      foto: form.foto.trim(),
      estado: form.estado.trim().toUpperCase(),
      idTipo: form.idTipo,
      horaEntrada: this.formatarHora(form.horaEntrada, form.minutoEntrada),
      horaSaida: this.formatarHora(form.horaSaida, form.minutoSaida),
      imgText: form.imgText,
      status: form.status
    };
  }

  private formatarHora(hora: number, minuto: number): string {
    return `${String(hora).padStart(2, '0')}:${String(minuto).padStart(2, '0')}`;
  }

  private normalizarHorario(valor: string | null | undefined): { hora: number; minuto: number } {
    if (!valor || !valor.includes(':')) {
      return { hora: 0, minuto: 0 };
    }

    const [hora, minuto] = valor.split(':').map((item) => Number(item) || 0);
    return { hora, minuto };
  }

  private montarPreviewImagem(base64: string | null | undefined): string | null {
    if (!base64) {
      return null;
    }

    if (base64.startsWith('data:')) {
      return base64;
    }

    return `data:image/jpeg;base64,${base64}`;
  }

  private comprimirImagem(base64: string): string {
    return base64.includes('base64,') ? base64.split('base64,')[1] : base64;
  }

  private extrairMensagemErro(error: unknown, mensagemPadrao: string): string {
    if (error instanceof HttpErrorResponse) {
      return error.error?.message ?? error.error ?? mensagemPadrao;
    }

    return mensagemPadrao;
  }
}