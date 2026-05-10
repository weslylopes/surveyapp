import {
  Component,
  ComponentRef,
  computed,
  inject,
  OnDestroy,
  OnInit,
  signal,
  Type,
  ViewChild,
  ViewContainerRef
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { ProgressBarModule } from 'primeng/progressbar';
import { StepperModule } from 'primeng/stepper';
import { MessageModule } from 'primeng/message';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { PesquisaService } from '../../core/pesquisa/pesquisa.service';
import { AuthService } from '../../core/auth/auth.service';
import {
  CodigoTipoStep,
  ContratoPesquisaDto,
  PesquisaOrdemDto,
  RespostaLocal
} from '../../core/pesquisa/pesquisa.models';
import { ISurveyStep, SurveyStepRegistry } from './survey-step.factory';
import { SimNaoStepComponent } from './steps/sim-nao-step/sim-nao-step.component';
import { HumorStepComponent } from './steps/humor-step/humor-step.component';
import { EstrelasStepComponent } from './steps/estrelas-step/estrelas-step.component';
import { SelecaoPessoaStepComponent } from './steps/selecao-pessoa-step/selecao-pessoa-step.component';
import { SelecaoProdutoStepComponent } from './steps/selecao-produto-step/selecao-produto-step.component';
import { IndicacaoStepComponent } from './steps/indicacao-step/indicacao-step.component';
import { SorteioStepComponent } from './steps/sorteio-step/sorteio-step.component';

/** Registro central por CodigoTipoStep — cobre todos os 7 tipos do seed */
const STEP_REGISTRY: SurveyStepRegistry = {
  SelecaoPessoa: SelecaoPessoaStepComponent,
  SelecaoProduto: SelecaoProdutoStepComponent,
  SimNao: SimNaoStepComponent,
  Humor: HumorStepComponent,
  Estrelas: EstrelasStepComponent,
  Indicacao: IndicacaoStepComponent,
  Sorteio: SorteioStepComponent
};

type ExecucaoStatus = 'carregando' | 'respondendo' | 'finalizando' | 'concluido' | 'erro';

@Component({
  selector: 'app-pesquisa-execucao',
  standalone: true,
  imports: [
    CommonModule,
    ButtonModule,
    CardModule,
    ProgressBarModule,
    StepperModule,
    MessageModule,
    ProgressSpinnerModule
  ],
  templateUrl: './pesquisa-execucao.page.html',
  styleUrl: './pesquisa-execucao.page.scss'
})
export class PesquisaExecucaoPage implements OnInit, OnDestroy {
  @ViewChild('stepHost', { read: ViewContainerRef }) stepHost!: ViewContainerRef;

  private readonly pesquisaService = inject(PesquisaService);
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly status = signal<ExecucaoStatus>('carregando');
  protected readonly mensagemErro = signal<string | null>(null);
  protected readonly contrato = signal<ContratoPesquisaDto | null>(null);
  protected readonly idResultado = signal<string | null>(null);
  protected readonly stepAtual = signal(0);
  protected readonly respostas = signal<RespostaLocal[]>([]);
  protected readonly salvandoResposta = signal(false);
  protected readonly mensagemConclusao = signal('Obrigado pela sua avaliação!');

  private stepRef: ComponentRef<ISurveyStep> | null = null;

  protected readonly totalSteps = computed(() => this.contrato()?.ordens.length ?? 0);
  protected readonly progresso = computed(() =>
    this.totalSteps() > 0 ? Math.round((this.stepAtual() / this.totalSteps()) * 100) : 0
  );
  protected readonly ordemAtual = computed<PesquisaOrdemDto | null>(() => {
    const ordens = this.contrato()?.ordens ?? [];
    const idx = this.stepAtual();
    return idx < ordens.length ? ordens[idx] : null;
  });

  ngOnInit(): void {
    console.log('[PesquisaExecucaoPage] 🚀 Component initialized!');
    console.log('[PesquisaExecucaoPage] Current URL:', window.location.href);
    console.log('[PesquisaExecucaoPage] Is authenticated?', this.authService.isAuthenticated());
    console.log('[PesquisaExecucaoPage] User role:', this.authService.role());

    const qrCodeGuid = this.route.snapshot.paramMap.get('qrCodeGuid');
    console.log('[PesquisaExecucaoPage] QR Code GUID from route params:', qrCodeGuid);

    if (!qrCodeGuid) {
      console.error('[PesquisaExecucaoPage] ❌ No QR Code provided!');
      this.setErro('QR Code inválido. Escaneie o código novamente.');
      return;
    }

    console.log('[PesquisaExecucaoPage] ✅ GUID found, loading contract...');
    this.carregarContrato(qrCodeGuid);
  }

  ngOnDestroy(): void {
    this.stepRef?.destroy();
  }

  // ── Fluxo de carregamento ──────────────────────────────────────────────

  private carregarContrato(qrCodeGuid: string): void {
    console.log('[carregarContrato] 📥 Requesting contract for GUID:', qrCodeGuid);
    this.status.set('carregando');

    this.pesquisaService
      .carregarContrato(qrCodeGuid)
      .pipe(
        finalize(() => {
          console.log('[carregarContrato] ✅ Observable complete (finalize)');
        })
      )
      .subscribe({
        next: (contrato) => {
          console.log('[carregarContrato] ✅ Contract loaded successfully:', {
            idResultado: contrato.idResultado,
            nomePesquisa: contrato.nomePesquisa,
            totalPerguntas: contrato.ordens.length
          });
          this.contrato.set(contrato);
          this.iniciarSessao(qrCodeGuid);
        },
        error: (err: unknown) => {
          console.error('[carregarContrato] ❌ Failed to load contract:', {
            error: err,
            url: `/api/pesquisas/contrato/${qrCodeGuid}`
          });
          this.setErro('Não foi possível carregar a pesquisa. Verifique o QR Code.');
          this.status.set('erro');
        }
      });
  }

  private iniciarSessao(qrCodeGuid: string): void {
    console.log('[iniciarSessao] 📝 Starting session for GUID:', qrCodeGuid);
    this.pesquisaService
      .iniciar({ qrCodeGuid, origem: 'QrCode' })
      .subscribe({
        next: (resultado) => {
          console.log('[iniciarSessao] ✅ Session started:', {
            idResultado: resultado.idResultado
          });
          this.idResultado.set(resultado.idResultado);
          this.status.set('respondendo');
          // Aguarda o ViewChild estar disponível
          setTimeout(() => {
            console.log('[iniciarSessao] Rendering first step...');
            this.renderizarStepAtual();
          }, 0);
        },
        error: (err: unknown) => {
          console.error('[iniciarSessao] ❌ Failed to start session:', err);
          this.setErro('Não foi possível iniciar a pesquisa. Tente novamente.');
          this.status.set('erro');
        }
      });
  }

  // ── Engine de execução passo a passo ─────────────────────────────────

  private renderizarStepAtual(): void {
    const ordem = this.ordemAtual();
    console.log('[renderizarStepAtual] Rendering step:', {
      stepIndex: this.stepAtual(),
      totalSteps: this.totalSteps(),
      ordem: ordem ? { id: ordem.id, codigoTipoStep: ordem.codigoTipoStep } : null,
      stepHostAvailable: !!this.stepHost
    });

    if (!ordem || !this.stepHost) {
      console.error('[renderizarStepAtual] ❌ Cannot render: ordem or stepHost missing');
      return;
    }

    this.stepRef?.destroy();
    this.stepHost.clear();

    // Usa codigoTipoStep (novo) com fallback para tipoAvalia legado
    const codigo = (ordem.codigoTipoStep ?? ordem.tipoAvalia) as CodigoTipoStep;
    const ComponentClass: Type<ISurveyStep> = STEP_REGISTRY[codigo] ?? SimNaoStepComponent;

    console.log('[renderizarStepAtual] ✅ Creating component:', {
      codigoTipoStep: codigo,
      ComponentName: ComponentClass.name
    });

    this.stepRef = this.stepHost.createComponent(ComponentClass);
    this.stepRef.instance.ordem = ordem;
    this.stepRef.instance.onResposta = (resposta: RespostaLocal) => this.onRespostaRecebida(resposta);
    this.stepRef.changeDetectorRef.detectChanges();
  }

  protected onRespostaRecebida(resposta: RespostaLocal): void {
    console.log('[onRespostaRecebida] Response received:', {
      idPesquisaOrdem: resposta.idPesquisaOrdem,
      valor: resposta.valor,
      nota: resposta.nota,
      timestamp: new Date().toISOString()
    });

    if (this.salvandoResposta()) {
      console.warn('[onRespostaRecebida] ⚠️ Already saving a response - skipping');
      return;
    }

    this.mensagemErro.set(null);

    // Acumula a resposta localmente
    this.respostas.update((atual) => {
      const filtrado = atual.filter(r => r.idPesquisaOrdem !== resposta.idPesquisaOrdem);
      return [...filtrado, resposta];
    });

    const idResultado = this.idResultado();
    const contrato = this.contrato();
    if (!idResultado || !contrato) return;

    // Modo incremental: POST imediato para cada resposta
    if (contrato.salvamentoIncremental) {
      this.salvandoResposta.set(true);
      this.pesquisaService.responder({
        idResultado,
        idPesquisaOrdem: resposta.idPesquisaOrdem,
        idPergunta: resposta.idPergunta,
        valor: resposta.valor,
        nota: resposta.nota,
        idPessoa: resposta.idPessoa,
        idProduto: resposta.idProduto
      }).subscribe({
        next: () => {
          this.salvandoResposta.set(false);
          this.avancarStep();
        },
        error: (err: unknown) => {
          this.salvandoResposta.set(false);
          console.error('Failed to save incremental answer:', err);
          this.mensagemErro.set('Nao foi possivel salvar esta resposta. Tente novamente.');
        }
      });

      return;
    }

    this.avancarStep();
  }

  private avancarStep(): void {
    const proximoIdx = this.stepAtual() + 1;

    if (proximoIdx >= this.totalSteps()) {
      this.finalizarPesquisa();
    } else {
      this.stepAtual.set(proximoIdx);
      this.renderizarStepAtual();
    }
  }

  private finalizarPesquisa(): void {
    const idResultado = this.idResultado();
    const contrato = this.contrato();
    if (!idResultado || !contrato) return;

    this.status.set('finalizando');
    this.stepRef?.destroy();

    // Modo atômico: envia todas as respostas juntas ao finalizar
    const respostasPayload = contrato.salvamentoIncremental ? null : this.respostas().map(r => ({
      idResultado,
      idPesquisaOrdem: r.idPesquisaOrdem,
      idPergunta: r.idPergunta,
      valor: r.valor,
      nota: r.nota,
      idPessoa: r.idPessoa,
      idProduto: r.idProduto
    }));

    this.pesquisaService
      .finalizar({ idResultado, indicacao: null, numeroContribuinte: null, respostas: respostasPayload })
      .subscribe({
        next: (resultado) => {
          this.mensagemConclusao.set(resultado.mensagem);
          this.status.set('concluido');
        },
        error: (err: unknown) => {
          console.error('Failed to finalize survey:', err);
          this.setErro('Ocorreu um erro ao finalizar a pesquisa. Tente novamente em instantes.');
        }
      });
  }

  private setErro(mensagem: string): void {
    this.mensagemErro.set(mensagem);
    this.status.set('erro');
  }

  protected reiniciar(): void {
    this.router.navigate(['/login']).catch(console.error);
  }
}
