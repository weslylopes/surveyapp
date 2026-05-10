import {
  Component,
  OnInit,
  computed,
  inject,
  signal
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { MessageModule } from 'primeng/message';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { RadioButtonModule } from 'primeng/radiobutton';
import { TagModule } from 'primeng/tag';
import { TextareaModule } from 'primeng/textarea';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { PesquisaService } from '../../../core/pesquisa/pesquisa.service';
import { SorteiosService } from '../../../core/management/sorteios.service';
import { AuthService } from '../../../core/auth/auth.service';
import {
  CodigoTipoStep,
  CriarPesquisaDto,
  CriarPesquisaOrdemDto,
  PesquisaDto,
  WizardContextoDto,
  WizardPerguntaDto,
  WizardSorteioDto,
  WizardTipoStepDto
} from '../../../core/pesquisa/pesquisa.models';
import { WizardStep, TipoPesquisa, SorteioInlineData } from './wizard-state.model';

/** Tipos de step que requerem avaliação (pergunta associada) */
const REQUER_PERGUNTA: CodigoTipoStep[] = ['SimNao', 'Humor', 'Estrelas'];

/** Tipos de step de seleção que devem ter avaliação a seguir */
const EH_SELECAO: CodigoTipoStep[] = ['SelecaoPessoa', 'SelecaoProduto'];

/** Ícones PrimeIcons por tipo de step */
const ICONE_MAP: Partial<Record<CodigoTipoStep, string>> = {
  SelecaoPessoa: 'pi-user',
  SelecaoProduto: 'pi-box',
  SimNao: 'pi-question-circle',
  Humor: 'pi-face-smile',
  Estrelas: 'pi-star',
  Indicacao: 'pi-comment',
  Sorteio: 'pi-ticket'
};

type CriacaoStatus = 'idle' | 'criando' | 'sucesso' | 'erro';

@Component({
  selector: 'app-pesquisa-wizard',
  standalone: true,
  providers: [MessageService],
  imports: [
    CommonModule,
    FormsModule,
    ButtonModule,
    CardModule,
    DropdownModule,
    InputTextModule,
    InputNumberModule,
    MessageModule,
    ProgressSpinnerModule,
    RadioButtonModule,
    TagModule,
    TextareaModule,
    ToastModule
  ],
  template: `
    <p-toast></p-toast>

    <div class="wizard-page">
      <!-- ── Header do Wizard ── -->
      <div class="wizard-header">
        <h2 class="wizard-titulo">Nova Pesquisa</h2>
        <div class="wizard-steps-indicator">
          @for (et of etapas; track et.num) {
            <div class="step-indicator" [class.ativo]="etapa() === et.num" [class.concluido]="etapa() > et.num">
              <span class="step-num">{{ et.num }}</span>
              <span class="step-label">{{ et.label }}</span>
            </div>
            @if (!$last) { <div class="step-conector"></div> }
          }
        </div>
      </div>

      <!-- ── Carregando contexto ── -->
      @if (carregandoContexto()) {
        <div class="loading-box">
          <p-progressSpinner strokeWidth="4"></p-progressSpinner>
          <p>Carregando dados...</p>
        </div>
      } @else if (erroContexto()) {
        <p-message severity="error" [text]="erroContexto()!"></p-message>
      } @else {

        <!-- ════════════════════════════════════════════════════════
             ETAPA 1 — Identidade da Pesquisa
        ════════════════════════════════════════════════════════ -->
        @if (etapa() === 1) {
          <div class="etapa-container">
            <h3>Etapa 1 — Identidade da Pesquisa</h3>

            @if (isMATRIZ()) {
              <p-message severity="info"
                text="Esta pesquisa será disponibilizada para todas as filiais da empresa. Somente você poderá visualizar os resultados.">
              </p-message>
            } @else {
              <p-message severity="info"
                text="Esta pesquisa será exclusiva da sua filial. Somente você poderá visualizar os resultados.">
              </p-message>
            }

            <div class="form-fields">
              <div class="field">
                <label>Nome da pesquisa <span class="obrigatorio">*</span></label>
                <input pInputText maxlength="255" placeholder="Ex: Avaliação de Atendimento"
                  [ngModel]="nome()" (ngModelChange)="nome.set($event)" />
                @if (erros1()['nome']) {
                  <small class="erro">{{ erros1()['nome'] }}</small>
                }
              </div>

              <div class="field">
                <label>Descrição</label>
                <textarea pTextarea [rows]="3" [autoResize]="true" maxlength="1000"
                  placeholder="Descreva brevemente o objetivo da pesquisa"
                  [ngModel]="descricao()" (ngModelChange)="descricao.set($event)">
                </textarea>
              </div>

              <div class="field">
                <label>Tipo da pesquisa <span class="obrigatorio">*</span></label>
                <p-dropdown
                  [options]="tiposPesquisa"
                  optionLabel="label"
                  optionValue="value"
                  placeholder="Selecione o tipo"
                  [ngModel]="tipoPesquisa()"
                  (ngModelChange)="tipoPesquisa.set($event)">
                </p-dropdown>
                @if (erros1()['tipo']) {
                  <small class="erro">{{ erros1()['tipo'] }}</small>
                }
              </div>

              <div class="field-row">
                <div class="field">
                  <label>Data de início (opcional)</label>
                  <input pInputText type="date"
                    [ngModel]="dataInicio()" (ngModelChange)="dataInicio.set($event)" />
                </div>
                <div class="field">
                  <label>Data de término (opcional)</label>
                  <input pInputText type="date"
                    [ngModel]="dataFim()" (ngModelChange)="dataFim.set($event)" />
                </div>
              </div>
            </div>

            <div class="acoes">
              <button pButton type="button" label="Cancelar" severity="secondary"
                class="p-button-outlined" (click)="cancelar()">
              </button>
              <button pButton type="button" label="Próximo" icon="pi pi-arrow-right" iconPos="right"
                severity="success" [disabled]="!podeAvancar1()" (click)="irParaEtapa(2)">
              </button>
            </div>
          </div>
        }

        <!-- ════════════════════════════════════════════════════════
             ETAPA 2 — Montagem dos Steps
        ════════════════════════════════════════════════════════ -->
        @if (etapa() === 2) {
          <div class="etapa-container">
            <h3>Etapa 2 — Montagem dos Steps</h3>

            <div class="montagem-layout">
              <!-- Catálogo -->
              <div class="catalogo-panel">
                <h4>Catálogo de Steps</h4>
                <p class="catalogo-hint">Clique para adicionar à sequência</p>
                @for (tipo of tipoStepsAtivos(); track tipo.id) {
                  <button type="button" class="catalogo-item" (click)="adicionarStep(tipo)">
                    <i [class]="'pi ' + iconeParaTipo(tipo.codigo)"></i>
                    <span class="item-label">{{ tipo.label }}</span>
                    <span class="item-desc">{{ tipo.descricao }}</span>
                  </button>
                }
              </div>

              <!-- Sequência -->
              <div class="sequencia-panel">
                <h4>Sequência <span class="badge-count">{{ steps().length }}</span></h4>

                @if (steps().length === 0) {
                  <div class="sequencia-vazia">
                    <i class="pi pi-inbox sequencia-vazia-icon"></i>
                    <p>Nenhum step adicionado ainda.<br>Use o catálogo ao lado para começar.</p>
                  </div>
                } @else {
                  @for (step of steps(); track step.uid; let idx = $index) {
                    <div class="seq-item" [class.seq-item-invalido]="!step.valido">
                      <!-- Header do item -->
                      <div class="seq-item-header">
                        <span class="seq-num">{{ idx + 1 }}</span>
                        <i [class]="'pi ' + step.icone"></i>
                        <span class="seq-label">{{ step.label }}</span>

                        @if (!step.valido) {
                          <p-tag severity="danger" value="Atenção" class="seq-alerta"></p-tag>
                        }

                        <div class="seq-acoes">
                          <button pButton type="button" icon="pi pi-arrow-up" severity="secondary"
                            class="p-button-sm p-button-text" [disabled]="idx === 0"
                            (click)="moverStep(idx, -1)">
                          </button>
                          <button pButton type="button" icon="pi pi-arrow-down" severity="secondary"
                            class="p-button-sm p-button-text" [disabled]="idx === steps().length - 1"
                            (click)="moverStep(idx, 1)">
                          </button>
                          <button pButton type="button" icon="pi pi-trash" severity="danger"
                            class="p-button-sm p-button-text" (click)="removerStep(idx)">
                          </button>
                        </div>
                      </div>

                      <!-- Erros de validação do step -->
                      @if (step.erros.length > 0) {
                        <div class="seq-erros">
                          @for (e of step.erros; track e) {
                            <small class="erro">{{ e }}</small>
                          }
                        </div>
                      }

                      <!-- Config: SimNao / Humor / Estrelas → selecionar pergunta -->
                      @if (requerPergunta(step.codigoTipoStep)) {
                        <div class="seq-config">
                          <label>Pergunta <span class="obrigatorio">*</span></label>
                          <p-dropdown
                            [options]="perguntasParaTipo(step.codigoTipoStep)"
                            optionLabel="label"
                            optionValue="value"
                            placeholder="Selecione uma pergunta"
                            [ngModel]="step.idPergunta"
                            (ngModelChange)="selecionarPergunta(idx, $event)">
                          </p-dropdown>
                          <div class="campo-objeto">
                            <label>Objeto (opcional) — ex: "Atendimento"</label>
                            <input pInputText maxlength="100" placeholder="Ex: Loja, Produto, Garçom"
                              [ngModel]="step.objeto"
                              (ngModelChange)="atualizarObjeto(idx, $event)" />
                          </div>
                        </div>
                      }

                      <!-- Config: Sorteio → selecionar ou criar -->
                      @if (step.codigoTipoStep === 'Sorteio') {
                        <div class="seq-config">
                          <label>Sorteio <span class="obrigatorio">*</span></label>
                          @if (!step.sorteioInline) {
                            <p-dropdown
                              [options]="sorteioOptions()"
                              optionLabel="label"
                              optionValue="value"
                              placeholder="Selecione um sorteio cadastrado"
                              [ngModel]="step.idSorteio"
                              (ngModelChange)="selecionarSorteio(idx, $event)">
                            </p-dropdown>
                            <button pButton type="button" label="+ Criar novo sorteio inline" severity="secondary"
                              class="p-button-sm p-button-text criar-inline-btn"
                              (click)="ativarSorteioInline(idx)">
                            </button>
                          } @else {
                            <div class="sorteio-inline-form">
                              <div class="field">
                                <label>Título <span class="obrigatorio">*</span></label>
                                <input pInputText [ngModel]="step.sorteioInline.titulo"
                                  (ngModelChange)="atualizarSorteioInline(idx, 'titulo', $event)" />
                              </div>
                              <div class="field">
                                <label>Descrição</label>
                                <input pInputText [ngModel]="step.sorteioInline.descricao"
                                  (ngModelChange)="atualizarSorteioInline(idx, 'descricao', $event)" />
                              </div>
                              <div class="field">
                                <label>Label do campo <span class="obrigatorio">*</span></label>
                                <input pInputText placeholder="Ex: CPF, Número do Cupom"
                                  [ngModel]="step.sorteioInline.labelCampo"
                                  (ngModelChange)="atualizarSorteioInline(idx, 'labelCampo', $event)" />
                              </div>
                              <div class="field">
                                <label>Tipo do campo</label>
                                <div class="radio-row">
                                  <p-radioButton name="tipoCampo{{ idx }}" value="Texto"
                                    [ngModel]="step.sorteioInline.tipoCampo"
                                    (ngModelChange)="atualizarSorteioInline(idx, 'tipoCampo', $event)">
                                  </p-radioButton>
                                  <label>Texto</label>
                                  <p-radioButton name="tipoCampo{{ idx }}" value="Numero"
                                    [ngModel]="step.sorteioInline.tipoCampo"
                                    (ngModelChange)="atualizarSorteioInline(idx, 'tipoCampo', $event)">
                                  </p-radioButton>
                                  <label>Número</label>
                                </div>
                              </div>
                              <button pButton type="button" label="Usar sorteio cadastrado" severity="secondary"
                                class="p-button-sm p-button-text"
                                (click)="desativarSorteioInline(idx)">
                              </button>
                            </div>
                          }
                        </div>
                      }
                    </div>
                  }
                }

                <!-- Alertas de validação da sequência -->
                @if (alertasSequencia().length > 0) {
                  <div class="alertas-sequencia">
                    @for (alerta of alertasSequencia(); track alerta.msg) {
                      <p-message [severity]="alerta.tipo" [text]="alerta.msg"></p-message>
                    }
                  </div>
                } @else if (steps().length > 0) {
                  <p-message severity="success" text="Sequência válida. Você pode avançar."></p-message>
                }
              </div>
            </div>

            <div class="acoes">
              <button pButton type="button" label="Voltar" icon="pi pi-arrow-left"
                severity="secondary" class="p-button-outlined" (click)="irParaEtapa(1)">
              </button>
              <button pButton type="button" label="Próximo" icon="pi pi-arrow-right" iconPos="right"
                severity="success" [disabled]="!podeAvancar2()" (click)="irParaEtapa(3)">
              </button>
            </div>
          </div>
        }

        <!-- ════════════════════════════════════════════════════════
             ETAPA 3 — Revisão da Sequência
        ════════════════════════════════════════════════════════ -->
        @if (etapa() === 3) {
          <div class="etapa-container">
            <h3>Etapa 3 — Revisão da Sequência</h3>

            <div class="revisao-layout">
              <!-- Painel de informações -->
              <div class="revisao-info">
                <p-card>
                  <ng-template pTemplate="title">Resumo</ng-template>
                  <div class="info-grid">
                    <span>Total de steps</span><strong>{{ steps().length }}</strong>
                    <span>Steps de seleção</span><strong>{{ contarTipo(EH_SELECAO_SET) }}</strong>
                    <span>Steps de avaliação</span><strong>{{ contarTipo(REQUER_PERGUNTA_SET) }}</strong>
                    <span>Tem sorteio</span><strong>{{ temSorteio() ? 'Sim' : 'Não' }}</strong>
                    <span>Tempo estimado</span><strong>{{ tempoEstimado() }} min</strong>
                  </div>
                </p-card>
              </div>

              <!-- Simulador mobile -->
              <div class="simulador-wrapper">
                <div class="simulador-phone">
                  <div class="simulador-header">
                    <span class="simulador-titulo">{{ nome() }}</span>
                    <span class="simulador-passo">{{ stepPreview() + 1 }} / {{ steps().length }}</span>
                  </div>
                  <div class="simulador-body">
                    @if (steps().length > 0) {
                      @let st = steps()[stepPreview()];
                      <div class="preview-step">
                        <i [class]="'pi ' + st.icone + ' preview-icon'"></i>
                        <p class="preview-label">{{ st.label }}</p>
                        @if (st.htmlPergunta) {
                          <p class="preview-pergunta" [innerHTML]="st.htmlPergunta"></p>
                        } @else if (st.idSorteio || st.sorteioInline) {
                          <p class="preview-pergunta">{{ tituloSorteioAtual(st) }}</p>
                        } @else {
                          <p class="preview-pergunta preview-sem-config">(sem pergunta configurada)</p>
                        }
                        @if (st.objeto) {
                          <p-tag [value]="st.objeto" severity="secondary"></p-tag>
                        }
                      </div>
                    }
                  </div>
                  <div class="simulador-nav">
                    <button pButton icon="pi pi-arrow-left" severity="secondary" class="p-button-text p-button-sm"
                      [disabled]="stepPreview() === 0" (click)="stepPreview.set(stepPreview() - 1)">
                    </button>
                    <button pButton icon="pi pi-arrow-right" severity="secondary" class="p-button-text p-button-sm"
                      [disabled]="stepPreview() === steps().length - 1" (click)="stepPreview.set(stepPreview() + 1)">
                    </button>
                  </div>
                </div>
              </div>
            </div>

            <div class="acoes">
              <button pButton type="button" label="Voltar" icon="pi pi-arrow-left"
                severity="secondary" class="p-button-outlined" (click)="irParaEtapa(2)">
              </button>
              <button pButton type="button" label="Próximo" icon="pi pi-arrow-right" iconPos="right"
                severity="success" (click)="irParaEtapa(4)">
              </button>
            </div>
          </div>
        }

        <!-- ════════════════════════════════════════════════════════
             ETAPA 4 — Configuração de Execução
        ════════════════════════════════════════════════════════ -->
        @if (etapa() === 4) {
          <div class="etapa-container">
            <h3>Etapa 4 — Configuração de Execução</h3>

            <div class="form-fields">
              <div class="field">
                <label>Modo de salvamento <span class="obrigatorio">*</span></label>
                <div class="modo-cards">
                  <button type="button" class="modo-card" [class.modo-selecionado]="modoIncremental()"
                    (click)="modoIncremental.set(true)">
                    <i class="pi pi-send modo-icone"></i>
                    <strong>Incremental</strong>
                    <span>Cada resposta é enviada ao servidor imediatamente.<br>
                      <em>Recomendado para: totens fixos com conexão estável.</em>
                    </span>
                  </button>
                  <button type="button" class="modo-card" [class.modo-selecionado]="!modoIncremental()"
                    (click)="modoIncremental.set(false)">
                    <i class="pi pi-database modo-icone"></i>
                    <strong>Bulk (atômico)</strong>
                    <span>Respostas enviadas todas ao finalizar.<br>
                      <em>Recomendado para: dispositivos móveis ou conexão instável.</em>
                    </span>
                  </button>
                </div>
              </div>

              <div class="field">
                <label>Timeout de sessão</label>
                <div class="timeout-row">
                  <p-inputNumber
                    [min]="1" [max]="60"
                    placeholder="Minutos (1-60)"
                    [ngModel]="timeoutMinutos()"
                    (ngModelChange)="timeoutMinutos.set($event)"
                    [disabled]="semTimeout()">
                  </p-inputNumber>
                  <div class="checkbox-row">
                    <input type="checkbox" id="semTimeout"
                      [checked]="semTimeout()" (change)="toggleSemTimeout()">
                    <label for="semTimeout">Sem timeout</label>
                  </div>
                </div>
                @if (erroTimeout()) {
                  <small class="erro">{{ erroTimeout() }}</small>
                }
              </div>

              <p-message severity="info"
                text="Após criar a pesquisa, um QR Code será gerado automaticamente. Você poderá copiar o link na tela de gerenciamento de pesquisas.">
              </p-message>
            </div>

            <div class="acoes">
              <button pButton type="button" label="Voltar" icon="pi pi-arrow-left"
                severity="secondary" class="p-button-outlined" (click)="irParaEtapa(3)">
              </button>
              <button pButton type="button" label="Próximo" icon="pi pi-arrow-right" iconPos="right"
                severity="success" [disabled]="!!erroTimeout()" (click)="irParaEtapa(5)">
              </button>
            </div>
          </div>
        }

        <!-- ════════════════════════════════════════════════════════
             ETAPA 5 — Confirmação e Criação
        ════════════════════════════════════════════════════════ -->
        @if (etapa() === 5) {
          <div class="etapa-container">

            @if (criacaoStatus() === 'sucesso' && pesquisaCriada()) {
              <!-- Tela de sucesso -->
              <div class="sucesso-box">
                <i class="pi pi-check-circle sucesso-icone"></i>
                <h3>Pesquisa criada com sucesso!</h3>
                <p>A pesquisa <strong>{{ pesquisaCriada()!.nome }}</strong> está pronta.</p>

                <div class="qr-box">
                  <p class="qr-label">Link de execução (para QR Code):</p>
                  <code class="qr-url">{{ urlExecucao(pesquisaCriada()!.qrCodeGuid) }}</code>
                  <button pButton type="button" icon="pi pi-copy" label="Copiar link"
                    severity="secondary" class="p-button-outlined"
                    (click)="copiarLink(pesquisaCriada()!.qrCodeGuid)">
                  </button>
                </div>

                <div class="sucesso-acoes">
                  <button pButton type="button" label="Ver pesquisa" icon="pi pi-eye"
                    (click)="navegarParaPesquisa(pesquisaCriada()!.id)">
                  </button>
                  <button pButton type="button" label="Criar outra pesquisa" icon="pi pi-plus"
                    severity="secondary" class="p-button-outlined" (click)="reiniciarWizard()">
                  </button>
                </div>
              </div>

            } @else {
              <!-- Resumo antes da criação -->
              <h3>Etapa 5 — Confirmação e Criação</h3>

              @if (criacaoStatus() === 'erro') {
                <p-message severity="error" [text]="errosCriacao()"></p-message>
              }

              <div class="resumo-box">
                <h4>Identidade da Pesquisa</h4>
                <table class="resumo-tabela">
                  <tr><td>Nome</td><td><strong>{{ nome() }}</strong></td></tr>
                  <tr><td>Tipo</td><td>{{ tipoPesquisa() }}</td></tr>
                  <tr><td>Descrição</td><td>{{ descricao() || 'Não informada' }}</td></tr>
                  <tr><td>Início</td><td>{{ dataInicio() || '—' }}</td></tr>
                  <tr><td>Término</td><td>{{ dataFim() || '—' }}</td></tr>
                  <tr><td>Visibilidade</td>
                    <td>{{ isMATRIZ() ? 'Padrão da empresa' : 'Exclusiva desta filial' }}</td>
                  </tr>
                </table>

                <h4>Sequência ({{ steps().length }} steps)</h4>
                <ol class="resumo-steps">
                  @for (step of steps(); track step.uid; let i = $index) {
                    <li>
                      <i [class]="'pi ' + step.icone"></i>
                      {{ step.label }}
                      @if (step.htmlPergunta) {
                        — <span [innerHTML]="step.htmlPergunta"></span>
                      } @else if (step.sorteioInline) {
                        — {{ step.sorteioInline.titulo }}
                      }
                    </li>
                  }
                </ol>

                <h4>Configuração de Execução</h4>
                <table class="resumo-tabela">
                  <tr><td>Modo</td><td>{{ modoIncremental() ? 'Incremental' : 'Bulk (atômico)' }}</td></tr>
                  <tr><td>Timeout</td>
                    <td>{{ semTimeout() ? 'Sem timeout' : (timeoutMinutos() + ' minutos') }}</td>
                  </tr>
                </table>
              </div>

              <div class="acoes">
                <button pButton type="button" label="Editar Steps" icon="pi pi-list"
                  severity="secondary" class="p-button-outlined" (click)="irParaEtapa(2)">
                </button>
                <button pButton type="button" label="Voltar" icon="pi pi-arrow-left"
                  severity="secondary" class="p-button-outlined" (click)="irParaEtapa(4)">
                </button>
                <button pButton type="button" label="Criar Pesquisa" icon="pi pi-check"
                  severity="success" [loading]="criacaoStatus() === 'criando'" (click)="criarPesquisa()">
                </button>
              </div>
            }
          </div>
        }

      } <!-- fim else carregando -->
    </div>
  `,
  styles: [`
    .wizard-page { max-width: 960px; margin: 0 auto; padding: 1.5rem; }

    /* Header / step indicator */
    .wizard-header { margin-bottom: 2rem; }
    .wizard-titulo { font-size: 1.5rem; font-weight: 700; margin-bottom: 1rem; }
    .wizard-steps-indicator {
      display: flex; align-items: center; gap: 0; flex-wrap: wrap;
    }
    .step-indicator {
      display: flex; align-items: center; gap: 0.4rem;
      padding: 0.4rem 0.8rem; border-radius: 20px;
      border: 2px solid var(--surface-border);
      font-size: 0.8rem; color: var(--text-color-secondary);
      transition: all 0.2s;
    }
    .step-indicator.ativo {
      border-color: var(--primary-color);
      color: var(--primary-color); font-weight: 700;
    }
    .step-indicator.concluido {
      border-color: var(--green-400); color: var(--green-600); background: var(--green-50);
    }
    .step-num {
      width: 20px; height: 20px; border-radius: 50%;
      background: currentColor; color: #fff; font-size: 0.7rem;
      display: flex; align-items: center; justify-content: center; font-weight: 700;
    }
    .step-conector {
      flex: 0 0 20px; height: 2px; background: var(--surface-border); margin: 0 4px;
    }

    /* Etapas */
    .loading-box { display: flex; flex-direction: column; align-items: center; gap: 1rem; padding: 3rem; }
    .etapa-container { display: flex; flex-direction: column; gap: 1.5rem; }
    .etapa-container h3 { font-size: 1.2rem; font-weight: 700; border-bottom: 2px solid var(--surface-border); padding-bottom: 0.5rem; }

    /* Formulário etapa 1 */
    .form-fields { display: flex; flex-direction: column; gap: 1rem; }
    .field { display: flex; flex-direction: column; gap: 0.35rem; }
    .field-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .obrigatorio { color: var(--red-500); }
    .erro { color: var(--red-500); font-size: 0.8rem; }
    input.p-inputtext, textarea.p-textarea { width: 100%; }
    p-dropdown { width: 100%; }

    /* Etapa 2 — montagem */
    .montagem-layout { display: grid; grid-template-columns: 220px 1fr; gap: 1.5rem; min-height: 400px; }
    .catalogo-panel { display: flex; flex-direction: column; gap: 0.5rem; }
    .catalogo-panel h4 { font-size: 0.95rem; margin-bottom: 0; }
    .catalogo-hint { font-size: 0.75rem; color: var(--text-color-secondary); margin: 0; }
    .catalogo-item {
      display: flex; flex-direction: column; gap: 0.1rem;
      padding: 0.6rem 0.75rem; border-radius: 8px;
      border: 1px solid var(--surface-border); background: var(--surface-card);
      cursor: pointer; text-align: left; transition: all 0.2s;
    }
    .catalogo-item:hover { border-color: var(--primary-color); background: var(--primary-50); }
    .item-label { font-weight: 600; font-size: 0.82rem; }
    .item-desc { font-size: 0.72rem; color: var(--text-color-secondary); }

    .sequencia-panel { display: flex; flex-direction: column; gap: 0.75rem; }
    .sequencia-panel h4 { font-size: 0.95rem; display: flex; align-items: center; gap: 0.5rem; }
    .badge-count {
      background: var(--primary-color); color: #fff; border-radius: 12px;
      padding: 0.1rem 0.5rem; font-size: 0.75rem;
    }
    .sequencia-vazia {
      display: flex; flex-direction: column; align-items: center; gap: 0.5rem;
      padding: 2rem; border: 2px dashed var(--surface-border); border-radius: 12px;
      color: var(--text-color-secondary);
    }
    .sequencia-vazia-icon { font-size: 2.5rem; }
    .seq-item {
      border: 1px solid var(--surface-border); border-radius: 10px;
      background: var(--surface-card); overflow: hidden;
    }
    .seq-item-invalido { border-color: var(--red-300); }
    .seq-item-header {
      display: flex; align-items: center; gap: 0.5rem; padding: 0.6rem 0.75rem;
      background: var(--surface-ground);
    }
    .seq-num {
      width: 22px; height: 22px; border-radius: 50%;
      background: var(--primary-color); color: #fff;
      font-size: 0.7rem; font-weight: 700;
      display: flex; align-items: center; justify-content: center;
    }
    .seq-label { font-weight: 600; font-size: 0.85rem; flex: 1; }
    .seq-alerta { margin-left: auto; }
    .seq-acoes { display: flex; gap: 0.1rem; }
    .seq-erros { padding: 0.5rem 0.75rem; display: flex; flex-direction: column; gap: 0.2rem; }
    .seq-config { padding: 0.75rem; display: flex; flex-direction: column; gap: 0.6rem; border-top: 1px solid var(--surface-border); }
    .seq-config label { font-size: 0.8rem; font-weight: 600; }
    .campo-objeto { display: flex; flex-direction: column; gap: 0.2rem; margin-top: 0.25rem; }
    .alertas-sequencia { display: flex; flex-direction: column; gap: 0.5rem; margin-top: 0.5rem; }
    .criar-inline-btn { padding: 0 !important; }
    .sorteio-inline-form { display: flex; flex-direction: column; gap: 0.5rem; border: 1px dashed var(--primary-200); border-radius: 8px; padding: 0.75rem; }
    .radio-row { display: flex; align-items: center; gap: 0.75rem; }

    /* Etapa 3 — revisão */
    .revisao-layout { display: grid; grid-template-columns: 1fr 280px; gap: 1.5rem; }
    .info-grid { display: grid; grid-template-columns: auto 1fr; gap: 0.5rem 1.5rem; font-size: 0.9rem; }
    .simulador-wrapper { display: flex; justify-content: center; }
    .simulador-phone {
      width: 280px; border-radius: 24px; border: 3px solid var(--surface-700);
      overflow: hidden; box-shadow: 0 8px 32px rgba(0,0,0,0.18);
      display: flex; flex-direction: column;
    }
    .simulador-header {
      background: var(--primary-color); color: #fff; padding: 0.75rem 1rem;
      display: flex; justify-content: space-between; font-size: 0.8rem;
    }
    .simulador-titulo { font-weight: 700; }
    .simulador-passo { opacity: 0.75; }
    .simulador-body { min-height: 220px; padding: 1rem; display: flex; flex-direction: column; }
    .preview-step { display: flex; flex-direction: column; align-items: center; gap: 0.75rem; text-align: center; }
    .preview-icon { font-size: 2.5rem; color: var(--primary-color); }
    .preview-label { font-weight: 700; font-size: 1rem; margin: 0; }
    .preview-pergunta { font-size: 0.85rem; color: var(--text-color-secondary); margin: 0; }
    .preview-sem-config { font-style: italic; }
    .simulador-nav { display: flex; justify-content: space-between; padding: 0.5rem; border-top: 1px solid var(--surface-border); }

    /* Etapa 4 — configuração */
    .modo-cards { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .modo-card {
      display: flex; flex-direction: column; gap: 0.4rem; padding: 1rem;
      border-radius: 12px; border: 2px solid var(--surface-border);
      background: var(--surface-card); cursor: pointer; text-align: left; transition: all 0.2s;
    }
    .modo-card:hover { border-color: var(--primary-color); }
    .modo-selecionado { border-color: var(--primary-color); background: var(--primary-50); }
    .modo-icone { font-size: 1.5rem; color: var(--primary-color); }
    .timeout-row { display: flex; align-items: center; gap: 1rem; }
    .checkbox-row { display: flex; align-items: center; gap: 0.4rem; cursor: pointer; font-size: 0.9rem; }

    /* Etapa 5 — confirmação */
    .resumo-box { display: flex; flex-direction: column; gap: 1rem; }
    .resumo-box h4 { font-size: 1rem; font-weight: 700; margin: 0; border-bottom: 1px solid var(--surface-border); padding-bottom: 0.25rem; }
    .resumo-tabela { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    .resumo-tabela td { padding: 0.3rem 0.5rem; border-bottom: 1px solid var(--surface-ground); }
    .resumo-tabela td:first-child { color: var(--text-color-secondary); width: 130px; }
    .resumo-steps { padding-left: 1.2rem; font-size: 0.9rem; display: flex; flex-direction: column; gap: 0.25rem; }

    /* Sucesso */
    .sucesso-box { display: flex; flex-direction: column; align-items: center; gap: 1.5rem; padding: 2rem; text-align: center; }
    .sucesso-icone { font-size: 4rem; color: var(--green-500); }
    .qr-box { display: flex; flex-direction: column; align-items: center; gap: 0.75rem; padding: 1rem; border: 2px dashed var(--primary-color); border-radius: 12px; width: 100%; }
    .qr-label { font-size: 0.85rem; color: var(--text-color-secondary); margin: 0; }
    .qr-url { font-size: 0.8rem; word-break: break-all; color: var(--primary-color); }
    .sucesso-acoes { display: flex; gap: 1rem; flex-wrap: wrap; justify-content: center; }

    /* Ações (botões footer) */
    .acoes { display: flex; gap: 0.75rem; justify-content: flex-end; padding-top: 1rem; border-top: 1px solid var(--surface-border); flex-wrap: wrap; }
  `]
})
export class PesquisaWizardComponent implements OnInit {
  protected readonly EH_SELECAO_SET = new Set<CodigoTipoStep>(EH_SELECAO);
  protected readonly REQUER_PERGUNTA_SET = new Set<CodigoTipoStep>(REQUER_PERGUNTA);

  private readonly pesquisaService = inject(PesquisaService);
  private readonly sorteiosService = inject(SorteiosService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly messageService = inject(MessageService);

  // ── Estado ────────────────────────────────────────────────────────────────
  protected readonly etapa = signal(1);
  protected readonly etapas = [
    { num: 1, label: 'Identidade' },
    { num: 2, label: 'Steps' },
    { num: 3, label: 'Revisão' },
    { num: 4, label: 'Configuração' },
    { num: 5, label: 'Confirmação' }
  ];

  // Etapa 1
  protected readonly nome = signal('');
  protected readonly descricao = signal('');
  protected readonly tipoPesquisa = signal<TipoPesquisa | null>(null);
  protected readonly dataInicio = signal<string | null>(null);
  protected readonly dataFim = signal<string | null>(null);
  protected readonly tiposPesquisa = [
    { label: 'Satisfação', value: 'Satisfacao' },
    { label: 'Humor', value: 'Humor' },
    { label: 'Estrelas', value: 'Estrelas' }
  ];

  // Etapa 2
  protected readonly steps = signal<WizardStep[]>([]);
  protected readonly stepPreview = signal(0);

  // Etapa 4
  protected readonly modoIncremental = signal(true);
  protected readonly timeoutMinutos = signal<number | null>(10);
  protected readonly semTimeout = signal(false);

  // Contexto
  protected readonly contexto = signal<WizardContextoDto | null>(null);
  protected readonly carregandoContexto = signal(false);
  protected readonly erroContexto = signal<string | null>(null);

  // Criação
  protected readonly criacaoStatus = signal<CriacaoStatus>('idle');
  protected readonly errosCriacao = signal('');
  protected readonly pesquisaCriada = signal<PesquisaDto | null>(null);

  // ── Computed ──────────────────────────────────────────────────────────────

  protected readonly tipoStepsAtivos = computed(() =>
    (this.contexto()?.tipoSteps ?? []).filter((t) => t.ativo).sort((a, b) => a.ordem - b.ordem)
  );

  protected readonly sorteioOptions = computed(() =>
    (this.contexto()?.sorteios ?? [])
      .filter((s) => s.ativo)
      .map((s) => ({ label: s.titulo, value: s.id }))
  );

  protected readonly erros1 = computed(() => {
    const e: Record<string, string> = {};
    if (!this.nome().trim()) e['nome'] = 'Nome é obrigatório.';
    if (!this.tipoPesquisa()) e['tipo'] = 'Tipo da pesquisa é obrigatório.';
    return e;
  });

  protected readonly alertasSequencia = computed(() => {
    const list: { tipo: string; msg: string }[] = [];
    const ss = this.steps();
    if (ss.length === 0) return list;
    if (ss.length === 1) list.push({ tipo: 'warn', msg: 'Considere adicionar mais steps para uma pesquisa mais completa.' });

    for (let i = 0; i < ss.length; i++) {
      const s = ss[i];
      if (EH_SELECAO.includes(s.codigoTipoStep)) {
        const prox = ss[i + 1];
        if (!prox || !REQUER_PERGUNTA.includes(prox.codigoTipoStep)) {
          list.push({ tipo: 'error', msg: `"${s.label}" deve ser seguido de pelo menos uma avaliação (Sim/Não, Humor ou Estrelas).` });
        }
      }
    }
    return list;
  });

  protected readonly erroTimeout = computed(() => {
    if (this.semTimeout()) return null;
    const t = this.timeoutMinutos();
    if (t === null) return null;
    if (t < 1 || t > 60) return 'Timeout deve ser entre 1 e 60 minutos.';
    return null;
  });

  protected readonly temSorteio = computed(() => this.steps().some((s) => s.codigoTipoStep === 'Sorteio'));

  protected readonly tempoEstimado = computed(() => {
    const secs = this.steps().length * 30;
    return Math.max(1, Math.ceil(secs / 60));
  });

  // ── Lifecycle ─────────────────────────────────────────────────────────────

  ngOnInit(): void {
    this.carregarContexto();
  }

  private carregarContexto(): void {
    this.carregandoContexto.set(true);
    this.pesquisaService
      .obterContextoWizard()
      .pipe(finalize(() => this.carregandoContexto.set(false)))
      .subscribe({
        next: (ctx) => this.contexto.set(ctx),
        error: () => this.erroContexto.set('Não foi possível carregar os dados do wizard. Tente recarregar a página.')
      });
  }

  // ── Helpers ───────────────────────────────────────────────────────────────

  protected isMATRIZ(): boolean {
    return this.authService.role() === 'MATRIZ' || this.authService.role() === 'DEVELOPER';
  }

  protected iconeParaTipo(codigo: CodigoTipoStep): string {
    return ICONE_MAP[codigo] ?? 'pi-circle';
  }

  protected requerPergunta(codigo: CodigoTipoStep): boolean {
    return REQUER_PERGUNTA.includes(codigo);
  }

  protected perguntasParaTipo(codigo: CodigoTipoStep): { label: string; value: number }[] {
    return (this.contexto()?.perguntas ?? [])
      .filter((p) => p.codigoTipoStep === codigo)
      .map((p) => ({
        label: p.htmlPergunta?.replace(/<[^>]+>/g, '') ?? `Pergunta ${p.id}`,
        value: p.id
      }));
  }

  protected tituloSorteio(idSorteio: number | null, sorteios: WizardSorteioDto[]): string {
    if (!idSorteio) return '';
    return sorteios.find((s) => s.id === idSorteio)?.titulo ?? '';
  }

  protected tituloSorteioAtual(step: WizardStep): string {
    if (step.sorteioInline) return step.sorteioInline.titulo;
    return this.tituloSorteio(step.idSorteio, this.contexto()?.sorteios ?? []);
  }

  protected contarTipo(tipos: Set<CodigoTipoStep>): number {
    return this.steps().filter((s) => tipos.has(s.codigoTipoStep)).length;
  }

  // ── Navegação ─────────────────────────────────────────────────────────────

  protected podeAvancar1(): boolean {
    return Object.keys(this.erros1()).length === 0;
  }

  protected podeAvancar2(): boolean {
    const ss = this.steps();
    return ss.length > 0 && this.alertasSequencia().every((a) => a.tipo !== 'error');
  }

  protected irParaEtapa(n: number): void {
    this.etapa.set(n);
    if (n === 3) this.stepPreview.set(0);
  }

  protected cancelar(): void {
    this.router.navigate(['/pesquisas']);
  }

  // ── Steps (Etapa 2) ───────────────────────────────────────────────────────

  protected adicionarStep(tipo: WizardTipoStepDto): void {
    const novo: WizardStep = {
      uid: crypto.randomUUID(),
      idTipoStep: tipo.id,
      codigoTipoStep: tipo.codigo,
      label: tipo.label,
      icone: this.iconeParaTipo(tipo.codigo),
      idPergunta: null,
      htmlPergunta: null,
      objeto: null,
      idSorteio: null,
      sorteioInline: null,
      valido: false,
      erros: []
    };
    this.steps.update((prev) => [...prev, this.validarStep(novo, prev.length, [...prev, novo])]);
    this.revalidarTodos();
  }

  protected removerStep(idx: number): void {
    this.steps.update((prev) => {
      const arr = prev.filter((_, i) => i !== idx);
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  protected moverStep(idx: number, dir: -1 | 1): void {
    this.steps.update((prev) => {
      const arr = [...prev];
      const tmp = arr[idx];
      arr[idx] = arr[idx + dir];
      arr[idx + dir] = tmp;
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  protected selecionarPergunta(idx: number, idPergunta: number): void {
    const pergunta = (this.contexto()?.perguntas ?? []).find((p) => p.id === idPergunta);
    this.steps.update((prev) => {
      const arr = [...prev];
      arr[idx] = { ...arr[idx], idPergunta, htmlPergunta: pergunta?.htmlPergunta ?? null };
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  protected atualizarObjeto(idx: number, valor: string): void {
    this.steps.update((prev) => {
      const arr = [...prev];
      arr[idx] = { ...arr[idx], objeto: valor || null };
      return arr;
    });
  }

  protected selecionarSorteio(idx: number, idSorteio: number): void {
    this.steps.update((prev) => {
      const arr = [...prev];
      arr[idx] = { ...arr[idx], idSorteio, sorteioInline: null };
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  protected ativarSorteioInline(idx: number): void {
    this.steps.update((prev) => {
      const arr = [...prev];
      arr[idx] = {
        ...arr[idx],
        idSorteio: null,
        sorteioInline: { titulo: '', descricao: null, imagem: null, labelCampo: 'CPF', tipoCampo: 'Texto' }
      };
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  protected desativarSorteioInline(idx: number): void {
    this.steps.update((prev) => {
      const arr = [...prev];
      arr[idx] = { ...arr[idx], sorteioInline: null };
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  protected atualizarSorteioInline(idx: number, campo: keyof SorteioInlineData, valor: unknown): void {
    this.steps.update((prev) => {
      const arr = [...prev];
      const atual = arr[idx].sorteioInline;
      if (!atual) return arr;
      arr[idx] = { ...arr[idx], sorteioInline: { ...atual, [campo]: valor } };
      return arr.map((s, i) => this.validarStep(s, i, arr));
    });
  }

  private validarStep(step: WizardStep, idx: number, todos: WizardStep[]): WizardStep {
    const erros: string[] = [];

    if (REQUER_PERGUNTA.includes(step.codigoTipoStep) && !step.idPergunta) {
      erros.push('Selecione uma pergunta para este step.');
    }

    if (step.codigoTipoStep === 'Sorteio') {
      if (!step.idSorteio && !step.sorteioInline) {
        erros.push('Selecione ou crie um sorteio.');
      } else if (step.sorteioInline && !step.sorteioInline.titulo.trim()) {
        erros.push('Informe o título do sorteio inline.');
      }
    }

    if (EH_SELECAO.includes(step.codigoTipoStep)) {
      const prox = todos[idx + 1];
      if (!prox || !REQUER_PERGUNTA.includes(prox.codigoTipoStep)) {
        erros.push(`"${step.label}" deve ser seguido de uma avaliação.`);
      }
    }

    return { ...step, valido: erros.length === 0, erros };
  }

  private revalidarTodos(): void {
    this.steps.update((prev) => prev.map((s, i) => this.validarStep(s, i, prev)));
  }

  // ── Etapa 4 ───────────────────────────────────────────────────────────────

  protected toggleSemTimeout(): void {
    this.semTimeout.update((v) => !v);
    if (this.semTimeout()) this.timeoutMinutos.set(null);
    else this.timeoutMinutos.set(10);
  }

  // ── Criação (Etapa 5) ─────────────────────────────────────────────────────

  protected async criarPesquisa(): Promise<void> {
    this.criacaoStatus.set('criando');
    this.errosCriacao.set('');

    // 1. Criar sorteios inline
    const sorteioIdMap = new Map<string, number>();
    const stepsComSorteioInline = this.steps().filter((s) => s.sorteioInline);

    for (const step of stepsComSorteioInline) {
      const si = step.sorteioInline!;
      const session = this.authService.session();
      if (!session) { this.falharCriacao('Sessão inválida.'); return; }

      try {
        const idSorteio = await new Promise<number>((resolve, reject) => {
          this.sorteiosService.criar({
            idSorteio: 0,
            idCliente: session.idCliente ?? 0,
            idFilial: session.idFilial ?? 0,
            titulo: si.titulo,
            descricao: si.descricao,
            imagem: si.imagem,
            labelCampo: si.labelCampo,
            tipoCampo: si.tipoCampo,
            ativo: true
          }).subscribe({ next: resolve, error: reject });
        });
        sorteioIdMap.set(step.uid, idSorteio);
      } catch {
        this.falharCriacao(`Falha ao criar sorteio "${si.titulo}". Tente novamente.`);
        return;
      }
    }

    // 2. Montar ordens
    const ordens: CriarPesquisaOrdemDto[] = this.steps().map((s, idx) => {
      let objeto = s.objeto ?? null;

      // Para sorteio inline, guarda o idSorteio gerado no campo objeto como JSON
      if (s.codigoTipoStep === 'Sorteio' && s.sorteioInline) {
        const idSorteio = sorteioIdMap.get(s.uid);
        if (idSorteio) {
          objeto = JSON.stringify({
            idSorteio,
            titulo: s.sorteioInline.titulo,
            descricao: s.sorteioInline.descricao,
            labelCampo: s.sorteioInline.labelCampo,
            tipoCampo: s.sorteioInline.tipoCampo
          });
        }
      } else if (s.codigoTipoStep === 'Sorteio' && s.idSorteio) {
        const sorteio = (this.contexto()?.sorteios ?? []).find((sr) => sr.id === s.idSorteio);
        if (sorteio) {
          objeto = JSON.stringify({
            idSorteio: sorteio.id,
            titulo: sorteio.titulo,
            descricao: sorteio.descricao,
            labelCampo: sorteio.labelCampo,
            tipoCampo: sorteio.tipoCampo
          });
        }
      }

      return {
        idPergunta: s.idPergunta ?? this.idPerguntaDefault(s),
        sequencia: idx + 1,
        idTipoStep: s.idTipoStep,
        objeto
      };
    });

    // 3. POST /api/pesquisas
    const dto: CriarPesquisaDto = {
      nome: this.nome(),
      descricao: this.descricao() || null,
      tipoPesquisa: this.tipoPesquisa() ?? 'Satisfacao',
      dataInicio: this.dataInicio(),
      dataFim: this.dataFim(),
      ordens
    };

    this.pesquisaService.criar(dto).subscribe({
      next: async (pesquisa) => {
        // 4. Salvar configuração da filial
        const session = this.authService.session();
        if (session?.idFilial) {
          try {
            await new Promise<void>((resolve, reject) => {
              this.pesquisaService.salvarConfiguracaoFilial({
                idPesquisa: pesquisa.id,
                salvamentoIncremental: this.modoIncremental(),
                timeoutMinutos: this.semTimeout() ? null : this.timeoutMinutos()
              }).subscribe({ next: () => resolve(), error: reject });
            });
          } catch {
            // Não bloqueia o fluxo — pesquisa já foi criada
            this.messageService.add({ severity: 'warn', summary: 'Aviso', detail: 'Pesquisa criada, mas a configuração de execução não foi salva.' });
          }
        }

        this.pesquisaCriada.set(pesquisa);
        this.criacaoStatus.set('sucesso');
      },
      error: (err: unknown) => {
        console.error('Failed to create survey:', err);
        this.falharCriacao('Falha ao criar pesquisa. Verifique os dados e tente novamente.');
      }
    });
  }

  private falharCriacao(msg: string): void {
    this.criacaoStatus.set('erro');
    this.errosCriacao.set(msg);
  }

  /** Retorna um idPergunta padrão para steps que não requerem pergunta */
  private idPerguntaDefault(step: WizardStep): number {
    // Steps sem pergunta (Sorteio, Indicacao, SelecaoPessoa, SelecaoProduto)
    // usam 0 como id de pergunta — o backend cria uma pergunta placeholder
    // ou ignora o campo. Fallback: primeira pergunta do tipo correspondente.
    const perguntas = (this.contexto()?.perguntas ?? []);
    const matching = perguntas.find((p) => p.codigoTipoStep === step.codigoTipoStep);
    return matching?.id ?? perguntas[0]?.id ?? 0;
  }

  protected urlExecucao(guid: string): string {
    return `${window.location.origin}/pesquisa/executar/${guid}`;
  }

  protected copiarLink(guid: string): void {
    navigator.clipboard.writeText(this.urlExecucao(guid)).then(() => {
      this.messageService.add({ severity: 'success', summary: 'Copiado!', detail: 'Link copiado para a área de transferência.' });
    });
  }

  protected navegarParaPesquisa(id: string): void {
    this.router.navigate(['/pesquisas'], { queryParams: { highlight: id } });
  }

  protected reiniciarWizard(): void {
    this.etapa.set(1);
    this.nome.set('');
    this.descricao.set('');
    this.tipoPesquisa.set(null);
    this.dataInicio.set(null);
    this.dataFim.set(null);
    this.steps.set([]);
    this.modoIncremental.set(true);
    this.timeoutMinutos.set(10);
    this.semTimeout.set(false);
    this.criacaoStatus.set('idle');
    this.pesquisaCriada.set(null);
  }
}
