import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { TextareaModule } from 'primeng/textarea';
import { TooltipModule } from 'primeng/tooltip';
import { PesquisaService } from '../../core/pesquisa/pesquisa.service';
import { AuthService } from '../../core/auth/auth.service';
import { PerguntasService, PerguntaDto } from '../../core/management/perguntas.service';
import {
  CriarPesquisaDto,
  CriarPesquisaOrdemDto,
  PesquisaDto,
  SalvarConfiguracaoFilialDto,
  TipoAvalia
} from '../../core/pesquisa/pesquisa.models';

interface OrdemForm {
  idPergunta: number | null;
  sequencia: number;
  tipoAvalia: TipoAvalia | null;
  objeto: string | null;
}

interface PesquisaForm {
  nome: string;
  descricao: string;
  ordens: OrdemForm[];
}

interface ConfigForm {
  idPesquisa: string;
  salvamentoIncremental: boolean;
  timeoutMinutos: number | null;
}

@Component({
  selector: 'app-pesquisas-page',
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
    TextareaModule,
    TooltipModule
  ],
  templateUrl: './pesquisas.page.html',
  styleUrl: './pesquisas.page.scss'
})
export class PesquisasPage {
  private readonly pesquisaService = inject(PesquisaService);
  private readonly perguntasService = inject(PerguntasService);
  private readonly router = inject(Router);
  protected readonly authService = inject(AuthService);

  protected readonly loading = signal(false);
  protected readonly salvando = signal(false);
  protected readonly modalVisivel = signal(false);
  protected readonly modalConfigVisivel = signal(false);
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly mensagemSucesso = signal<string | null>(null);
  protected readonly pesquisas = signal<PesquisaDto[]>([]);
  protected readonly perguntas = signal<PerguntaDto[]>([]);

  protected readonly tiposAvalia: { label: string; value: TipoAvalia }[] = [
    { label: 'Sim / Nao (Satisfacao)', value: 'SimNao' },
    { label: 'Humor (Funcionario)', value: 'Humor' },
    { label: 'Estrelas (1-5)', value: 'Estrela' }
  ];

  protected readonly form = signal<PesquisaForm>({
    nome: '',
    descricao: '',
    ordens: []
  });

  protected readonly configForm = signal<ConfigForm>({
    idPesquisa: '',
    salvamentoIncremental: false,
    timeoutMinutos: null
  });

  protected readonly tituloModal = computed(() => 'Nova Pesquisa');
  protected readonly isFilial = computed(() => this.authService.isFilial());
  protected readonly podeCriarPesquisa = computed(() => this.authService.isFilial() || this.authService.isDeveloper());

  constructor() {
    this.carregarPesquisas();
    this.carregarPerguntas();
  }

  protected carregarPesquisas(): void {
    this.loading.set(true);
    this.mensagemErro.set(null);

    this.pesquisaService
      .listar()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (lista) => this.pesquisas.set(lista),
        error: (err: unknown) => {
          console.error('Failed to load surveys:', err);
          this.mensagemErro.set('Nao foi possivel carregar as pesquisas.');
        }
      });
  }

  private carregarPerguntas(): void {
    const idFilial = this.authService.session()?.idFilial;
    if (!idFilial) {
      return;
    }

    this.perguntasService.listarPorFilial(idFilial).subscribe({
      next: (lista) => this.perguntas.set(lista),
      error: (err: unknown) => console.error('Failed to load questions:', err)
    });
  }

  protected abrirNovo(): void {
    this.router.navigate(['/pesquisas/nova']);
  }

  protected fecharModal(): void {
    this.modalVisivel.set(false);
    this.mensagemErro.set(null);
  }

  protected adicionarOrdem(): void {
    this.form.update((f) => ({
      ...f,
      ordens: [
        ...f.ordens,
        { idPergunta: null, sequencia: f.ordens.length + 1, tipoAvalia: null, objeto: null }
      ]
    }));
  }

  protected removerOrdem(idx: number): void {
    this.form.update((f) => ({
      ...f,
      ordens: f.ordens
        .filter((_, i) => i !== idx)
        .map((o, i) => ({ ...o, sequencia: i + 1 }))
    }));
  }

  protected atualizarOrdem(idx: number, campo: keyof OrdemForm, valor: unknown): void {
    this.form.update((f) => {
      const novas = [...f.ordens];
      novas[idx] = { ...novas[idx], [campo]: valor };
      return { ...f, ordens: novas };
    });
  }

  protected moverOrdemParaCima(idx: number): void {
    if (idx <= 0) {
      return;
    }

    this.form.update((f) => {
      const novas = [...f.ordens];
      [novas[idx - 1], novas[idx]] = [novas[idx], novas[idx - 1]];
      const normalizadas = novas.map((o, i) => ({ ...o, sequencia: i + 1 }));
      return { ...f, ordens: normalizadas };
    });
  }

  protected moverOrdemParaBaixo(idx: number): void {
    this.form.update((f) => {
      if (idx >= f.ordens.length - 1) {
        return f;
      }

      const novas = [...f.ordens];
      [novas[idx], novas[idx + 1]] = [novas[idx + 1], novas[idx]];
      const normalizadas = novas.map((o, i) => ({ ...o, sequencia: i + 1 }));
      return { ...f, ordens: normalizadas };
    });
  }

  protected salvar(): void {
    if (!this.podeCriarPesquisa()) {
      this.mensagemErro.set('Seu perfil nao pode criar pesquisas.');
      return;
    }

    const f = this.form();

    if (!f.nome.trim()) {
      this.mensagemErro.set('Informe o nome da pesquisa.');
      return;
    }

    if (!f.descricao.trim()) {
      this.mensagemErro.set('Informe a descricao da pesquisa.');
      return;
    }

    if (f.ordens.length === 0) {
      this.mensagemErro.set('Adicione pelo menos uma pergunta.');
      return;
    }

    if (f.ordens.some((o) => !o.idPergunta)) {
      this.mensagemErro.set('Selecione a pergunta em todos os itens da sequencia.');
      return;
    }

    this.salvando.set(true);
    this.mensagemErro.set(null);

    const dto: CriarPesquisaDto = {
      nome: f.nome.trim(),
      descricao: f.descricao.trim(),
      tipoPesquisa: this.resolverTipoPesquisa(f.ordens),
      dataInicio: null,
      dataFim: null,
      ordens: f.ordens.map<CriarPesquisaOrdemDto>((o) => ({
        idPergunta: o.idPergunta!,
        sequencia: o.sequencia,
        idTipoStep: this.tipoAvaliaPara(o.tipoAvalia),
        objeto: o.objeto
      }))
    };

    this.pesquisaService
      .criar(dto)
      .pipe(finalize(() => this.salvando.set(false)))
      .subscribe({
        next: () => {
          this.mensagemSucesso.set('Pesquisa criada com sucesso!');
          this.modalVisivel.set(false);
          this.carregarPesquisas();
        },
        error: (err: unknown) => {
          console.error('Failed to create survey:', err);
          this.mensagemErro.set('Nao foi possivel salvar a pesquisa.');
        }
      });
  }

  protected desativar(id: string): void {
    this.pesquisaService.desativar(id).subscribe({
      next: () => {
        this.mensagemSucesso.set('Pesquisa desativada.');
        this.carregarPesquisas();
      },
      error: (err: unknown) => {
        console.error('Failed to deactivate survey:', err);
        this.mensagemErro.set('Nao foi possivel desativar a pesquisa.');
      }
    });
  }

  protected abrirConfiguracaoFilial(idPesquisa: string): void {
    if (!this.podeCriarPesquisa()) {
      this.mensagemErro.set('Seu perfil nao pode configurar pesquisas.');
      return;
    }

    this.configForm.set({ idPesquisa, salvamentoIncremental: false, timeoutMinutos: null });
    this.modalConfigVisivel.set(true);
  }

  protected salvarConfiguracao(): void {
    const cf = this.configForm();
    if (!cf.idPesquisa) {
      return;
    }

    const dto: SalvarConfiguracaoFilialDto = {
      idPesquisa: cf.idPesquisa,
      salvamentoIncremental: cf.salvamentoIncremental,
      timeoutMinutos: cf.timeoutMinutos
    };

    this.pesquisaService.salvarConfiguracaoFilial(dto).subscribe({
      next: () => {
        this.mensagemSucesso.set('Configuracao salva!');
        this.modalConfigVisivel.set(false);
      },
      error: (err: unknown) => {
        console.error('Failed to save filial config:', err);
        this.mensagemErro.set('Nao foi possivel salvar a configuracao.');
      }
    });
  }

  protected copiarQrLink(qrCodeGuid: string): void {
    const url = `${window.location.origin}/pesquisa/executar/${qrCodeGuid}`;
    navigator.clipboard.writeText(url).catch(console.error);
    this.mensagemSucesso.set('Link do QR Code copiado!');
  }

  protected atualizarFormNome(v: string): void {
    this.form.update((f) => ({ ...f, nome: v }));
  }

  protected atualizarFormDescricao(v: string): void {
    this.form.update((f) => ({ ...f, descricao: v }));
  }

  protected atualizarConfigIncremental(v: boolean): void {
    this.configForm.update((c) => ({ ...c, salvamentoIncremental: v }));
  }

  protected labelTipoAvalia(tipo: string): string {
    if (!tipo) {
      return 'Nao definido';
    }

    if (tipo === 'Estrelas') {
      return 'Estrelas (1-5)';
    }

    return this.tiposAvalia.find((t) => t.value === tipo)?.label ?? tipo;
  }

  protected perguntaLabel(idPergunta: number | null): string {
    if (!idPergunta) {
      return '—';
    }

    const p = this.perguntas().find((q) => q.idPergunta === idPergunta);
    return p?.descricao ?? String(idPergunta);
  }

  /** Mapa de fallback: converte TipoAvalia legado para IdTipoStep seedado no backend */
  private tipoAvaliaPara(tipoAvalia: TipoAvalia | null): number {
    const mapa: Record<string, number> = {
      SimNao: 3,
      Humor: 4,
      Estrela: 5,
      Estrelas: 5
    };
    return mapa[tipoAvalia ?? 'SimNao'] ?? 3;
  }

  private resolverTipoPesquisa(ordens: OrdemForm[]): string {
    const primeiroTipoSelecionado = ordens.find((o) => !!o.tipoAvalia)?.tipoAvalia;

    if (primeiroTipoSelecionado === 'Humor') {
      return 'Humor';
    }

    if (primeiroTipoSelecionado === 'Estrela' || primeiroTipoSelecionado === 'Estrelas') {
      return 'Estrela';
    }

    return 'SimNao';
  }
}
