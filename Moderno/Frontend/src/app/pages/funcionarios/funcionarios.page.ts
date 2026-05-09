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
import {
  FuncionarioDto,
  FuncionarioUpsertDto,
  FuncionariosService
} from '../../core/management/funcionarios.service';

interface FuncionarioFormState {
  idFuncionario: number | null;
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
  funcao: string;
  horaEntrada: number;
  minutoEntrada: number;
  horaSaida: number;
  minutoSaida: number;
  foto: string;
  imgText: string;
}

@Component({
  selector: 'app-funcionarios-page',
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
  templateUrl: './funcionarios.page.html',
  styleUrl: './funcionarios.page.scss'
})
export class FuncionariosPage {
  private readonly funcionariosService = inject(FuncionariosService);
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
  protected readonly funcionarios = signal<FuncionarioDto[]>([]);
  protected readonly filialId = signal<number | null>(this.authService.session()?.idFilial ?? null);
  protected readonly clienteId = signal<number | null>(this.authService.session()?.idCliente ?? null);

  protected readonly statusOptions = [
    { label: 'Ativo', value: 'ATIVO' },
    { label: 'Inativo', value: 'INATIVO' }
  ];

  protected readonly funcaoOptions = [
    { label: 'Atendente', value: 'Atendente' },
    { label: 'Caixa', value: 'Caixa' },
    { label: 'Gerente', value: 'Gerente' },
    { label: 'Supervisor', value: 'Supervisor' }
  ];

  protected readonly form = signal<FuncionarioFormState>(this.criarFormularioInicial());

  protected readonly tituloFormulario = computed(() =>
    this.form().idFuncionario ? 'Editar funcionario' : 'Novo funcionario'
  );

  constructor() {
    this.carregarFuncionarios();
  }

  protected carregarFuncionarios(): void {
    const idFilial = this.filialId();
    if (!idFilial) {
      this.mensagemErro.set('Contexto de filial nao encontrado na sessao. Efetue novo login.');
      this.funcionarios.set([]);
      return;
    }

    this.loading.set(true);
    this.mensagemErro.set(null);

    this.funcionariosService
      .listarPorFilial(idFilial, this.filtroNome())
      .pipe(
        finalize(() => {
          this.loading.set(false);
        })
      )
      .subscribe({
        next: (itens) => {
          this.funcionarios.set(itens);
        },
        error: (error: unknown) => {
          console.error('Failed to load employees:', error);
          this.mensagemErro.set('Nao foi possivel carregar os funcionarios.');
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
      this.mensagemErro.set('Selecione uma foto para gerar o Base64 do funcionario.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    const payload = this.mapearPayload(form, idCliente, idFilial);
    const requisicao$ = form.idFuncionario
      ? this.funcionariosService.atualizar(form.idFuncionario, payload)
      : this.funcionariosService.criar(payload);

    requisicao$
      .pipe(
        finalize(() => {
          this.salvando.set(false);
        })
      )
      .subscribe({
        next: () => {
          this.mensagemSucesso.set('Funcionario salvo com sucesso.');
          this.form.set(this.criarFormularioInicial());
          this.modalVisivel.set(false);
          this.carregarFuncionarios();
        },
        error: (error: unknown) => {
          console.error('Failed to save employee:', error);
          this.mensagemErro.set(this.extrairMensagemErro(error, 'Nao foi possivel salvar o funcionario.'));
        }
      });
  }

  protected selecionar(item: FuncionarioDto): void {
    const entrada = this.normalizarHorario(item.horaEntrada);
    const saida = this.normalizarHorario(item.horaSaida);

    this.form.set({
      idFuncionario: item.idFuncionario,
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
      funcao: item.funcao ?? 'Atendente',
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

  protected inativar(idFuncionario: number): void {
    this.mensagemErro.set(null);
    this.mensagemSucesso.set(null);

    this.funcionariosService.inativar(idFuncionario).subscribe({
      next: () => {
        this.mensagemSucesso.set('Funcionario inativado com sucesso.');
        if (this.form().idFuncionario === idFuncionario) {
          this.form.set(this.criarFormularioInicial());
        }
        this.carregarFuncionarios();
      },
      error: (error: unknown) => {
        console.error('Failed to deactivate employee:', error);
        this.mensagemErro.set('Nao foi possivel inativar o funcionario.');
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

  protected async selecionarFoto(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    if (!file.type.startsWith('image/')) {
      this.mensagemErro.set('Selecione um arquivo de imagem valido.');
      return;
    }

    this.mensagemErro.set(null);

    try {
      const { dataUrl, base64 } = await this.converterImagemParaBase64Otimizada(file);

      this.form.update((estadoAtual) => ({
        ...estadoAtual,
        foto: file.name,
        imgText: base64
      }));

      this.fotoPreview.set(dataUrl || null);
    } catch (error: unknown) {
      console.error('Failed to process image:', error);
      this.mensagemErro.set('Nao foi possivel processar a imagem selecionada.');
    } finally {
      // Permite selecionar o mesmo arquivo novamente, caso necessario.
      input.value = '';
    }
  }

  private async converterImagemParaBase64Otimizada(file: File): Promise<{ dataUrl: string; base64: string }> {
    const originalDataUrl = await this.lerArquivoComoDataUrl(file);
    const image = await this.carregarImagem(originalDataUrl);

    const { width, height } = this.calcularDimensoesProporcionais(
      image.width,
      image.height,
      this.imageMaxDimension
    );

    const canvas = document.createElement('canvas');
    canvas.width = width;
    canvas.height = height;

    const context = canvas.getContext('2d');
    if (!context) {
      throw new Error('Canvas 2D context not available.');
    }

    context.drawImage(image, 0, 0, width, height);

    const outputMimeType = 'image/jpeg';
    const optimizedDataUrl = this.gerarDataUrlComLimite(canvas, outputMimeType, this.imageMaxBytes);

    if (!optimizedDataUrl) {
      throw new Error('Image could not be reduced to the configured size limit.');
    }

    const separatorIndex = optimizedDataUrl.indexOf(',');
    const base64 = separatorIndex >= 0 ? optimizedDataUrl.substring(separatorIndex + 1) : '';

    return {
      dataUrl: optimizedDataUrl,
      base64
    };
  }

  private gerarDataUrlComLimite(
    sourceCanvas: HTMLCanvasElement,
    mimeType: string,
    maxBytes: number
  ): string | null {
    const qualitySteps = [
      this.imageJpegQuality,
      0.75,
      0.65,
      0.55,
      0.45,
      0.35
    ];

    const scaleSteps = [1, 0.9, 0.8, 0.7, 0.6, 0.5, 0.4];

    for (const scale of scaleSteps) {
      const canvas = this.criarCanvasEscalado(sourceCanvas, scale);

      for (const quality of qualitySteps) {
        const dataUrl = canvas.toDataURL(mimeType, quality);
        const bytes = this.calcularBytesDataUrl(dataUrl);

        if (bytes <= maxBytes) {
          return dataUrl;
        }
      }
    }

    return null;
  }

  private criarCanvasEscalado(sourceCanvas: HTMLCanvasElement, scale: number): HTMLCanvasElement {
    if (scale === 1) {
      return sourceCanvas;
    }

    const scaledCanvas = document.createElement('canvas');
    scaledCanvas.width = Math.max(1, Math.round(sourceCanvas.width * scale));
    scaledCanvas.height = Math.max(1, Math.round(sourceCanvas.height * scale));

    const context = scaledCanvas.getContext('2d');
    if (!context) {
      throw new Error('Canvas 2D context not available while scaling image.');
    }

    context.drawImage(sourceCanvas, 0, 0, scaledCanvas.width, scaledCanvas.height);
    return scaledCanvas;
  }

  private calcularBytesDataUrl(dataUrl: string): number {
    const base64Part = dataUrl.split(',')[1] ?? '';
    const padding = (base64Part.match(/=+$/)?.[0].length ?? 0);
    return Math.floor((base64Part.length * 3) / 4) - padding;
  }

  private lerArquivoComoDataUrl(file: File): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();

      reader.onload = () => {
        if (typeof reader.result === 'string') {
          resolve(reader.result);
          return;
        }

        reject(new Error('Invalid file read result.'));
      };

      reader.onerror = () => {
        reject(reader.error ?? new Error('Failed to read file as data URL.'));
      };

      reader.readAsDataURL(file);
    });
  }

  private carregarImagem(src: string): Promise<HTMLImageElement> {
    return new Promise((resolve, reject) => {
      const image = new Image();

      image.onload = () => {
        resolve(image);
      };

      image.onerror = () => {
        reject(new Error('Failed to decode image.'));
      };

      image.src = src;
    });
  }

  private calcularDimensoesProporcionais(
    larguraOriginal: number,
    alturaOriginal: number,
    maxDimension: number
  ): { width: number; height: number } {
    if (larguraOriginal <= maxDimension && alturaOriginal <= maxDimension) {
      return {
        width: larguraOriginal,
        height: alturaOriginal
      };
    }

    const escala = Math.min(maxDimension / larguraOriginal, maxDimension / alturaOriginal);

    return {
      width: Math.max(1, Math.round(larguraOriginal * escala)),
      height: Math.max(1, Math.round(alturaOriginal * escala))
    };
  }

  protected inativarEmEdicao(): void {
    const id = this.form().idFuncionario;
    if (!id) {
      return;
    }

    this.inativar(id);
    this.modalVisivel.set(false);
  }

  protected atualizarTexto(campo: keyof FuncionarioFormState, valor: string): void {
    this.form.update((estadoAtual) => ({
      ...estadoAtual,
      [campo]: valor
    }));
  }

  protected atualizarData(valor: Date | null): void {
    this.form.update((estadoAtual) => ({
      ...estadoAtual,
      dataNascimento: valor
    }));
  }

  protected atualizarNumero(campo: keyof FuncionarioFormState, valor: number | null | undefined): void {
    this.form.update((estadoAtual) => ({
      ...estadoAtual,
      [campo]: valor ?? 0
    }));
  }

  protected severityPorStatus(status: string | null): 'success' | 'danger' {
    return status?.toUpperCase() === 'ATIVO' ? 'success' : 'danger';
  }

  private criarFormularioInicial(): FuncionarioFormState {
    return {
      idFuncionario: null,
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
      funcao: 'Atendente',
      horaEntrada: 8,
      minutoEntrada: 0,
      horaSaida: 18,
      minutoSaida: 0,
      foto: '',
      imgText: ''
    };
  }

  private mapearPayload(form: FuncionarioFormState, idCliente: number, idFilial: number): FuncionarioUpsertDto {
    return {
      idFuncionario: form.idFuncionario ?? 0,
      idCliente,
      idFilial,
      nome: form.nome.trim().toUpperCase(),
      sobrenome: form.sobrenome.trim().toUpperCase(),
      profissao: form.profissao.trim().toUpperCase(),
      endereco: form.endereco.trim().toUpperCase(),
      bairro: form.bairro.trim().toUpperCase(),
      cidade: form.cidade.trim().toUpperCase(),
      rg: form.rg.trim().toUpperCase(),
      cpf: form.cpf.trim(),
      dataNascimento: (form.dataNascimento ?? new Date()).toISOString(),
      foto: form.foto.trim() || 'FUNCIONARIO_BASE64',
      estado: form.estado.trim().toUpperCase(),
      funcao: form.funcao,
      horaEntrada: this.montarHorario(form.horaEntrada, form.minutoEntrada),
      horaSaida: this.montarHorario(form.horaSaida, form.minutoSaida),
      imgText: form.imgText.trim() || null,
      status: form.status
    };
  }

  private montarPreviewImagem(imgText: string | null): string | null {
    if (!imgText || !imgText.trim()) {
      return null;
    }

    if (imgText.startsWith('data:image/')) {
      return imgText;
    }

    return `data:image/jpeg;base64,${imgText}`;
  }

  private montarHorario(hora: number, minuto: number): string {
    const horaNormalizada = this.duasCasas(this.limitar(hora, 0, 23));
    const minutoNormalizado = this.duasCasas(this.limitar(minuto, 0, 59));
    return `${horaNormalizada}${minutoNormalizado}`;
  }

  private normalizarHorario(horario: string | null): { hora: number; minuto: number } {
    if (!horario) {
      return { hora: 0, minuto: 0 };
    }

    const valorNumerico = horario.replace(':', '').padStart(4, '0');
    const hora = Number(valorNumerico.substring(0, 2));
    const minuto = Number(valorNumerico.substring(2, 4));

    return {
      hora: Number.isNaN(hora) ? 0 : hora,
      minuto: Number.isNaN(minuto) ? 0 : minuto
    };
  }

  private duasCasas(valor: number): string {
    return valor.toString().padStart(2, '0');
  }

  private limitar(valor: number, min: number, max: number): number {
    return Math.min(Math.max(valor, min), max);
  }

  private extrairMensagemErro(error: unknown, fallback: string): string {
    if (!(error instanceof HttpErrorResponse)) {
      return fallback;
    }

    if (typeof error.error === 'string' && error.error.trim()) {
      return error.error;
    }

    if (error.error && typeof error.error === 'object') {
      const message = (error.error as { message?: string }).message;
      if (typeof message === 'string' && message.trim()) {
        return message;
      }
    }

    return fallback;
  }
}
