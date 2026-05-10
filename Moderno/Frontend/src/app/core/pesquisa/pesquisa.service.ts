import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ConfiguracaoPesquisaFilialDto,
  ContratoPesquisaDto,
  CriarPesquisaDto,
  CriarPesquisaOrdemDto,
  FinalizarPesquisaDto,
  IniciarPesquisaDto,
  IniciarPesquisaResultadoDto,
  PesquisaConcluidaDto,
  PesquisaDto,
  ResponderPerguntaDto,
  SalvarConfiguracaoFilialDto,
  WizardContextoDto
} from './pesquisa.models';

@Injectable({ providedIn: 'root' })
export class PesquisaService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/pesquisas`;

  // ── Gerenciamento de templates (Backoffice) ────────────────────────────

  listar(): Observable<PesquisaDto[]> {
    return this.http.get<PesquisaDto[]>(this.base);
  }

  obterPorId(id: string): Observable<PesquisaDto> {
    return this.http.get<PesquisaDto>(`${this.base}/${id}`);
  }

  criar(dto: CriarPesquisaDto): Observable<PesquisaDto> {
    return this.http.post<PesquisaDto>(this.base, dto);
  }

  atualizarOrdens(id: string, ordens: CriarPesquisaOrdemDto[]): Observable<PesquisaDto> {
    return this.http.put<PesquisaDto>(`${this.base}/${id}/ordens`, ordens);
  }

  desativar(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  // ── Configuração por Filial ────────────────────────────────────────────

  salvarConfiguracaoFilial(dto: SalvarConfiguracaoFilialDto): Observable<ConfiguracaoPesquisaFilialDto> {
    return this.http.post<ConfiguracaoPesquisaFilialDto>(`${this.base}/configuracao-filial`, dto);
  }

  /** Retorna o contexto completo necessário para o wizard de criação de pesquisa */
  obterContextoWizard(): Observable<WizardContextoDto> {
    return this.http.get<WizardContextoDto>(`${this.base}/wizard/contexto`);
  }

  // ── Workflow de execução (AVALIACAO via QR Code) ───────────────────────

  /**
   * Carrega o contrato completo da pesquisa via GUID do QR Code.
   * O backend valida o escopo do tenant AVALIACAO antes de retornar.
   */
  carregarContrato(qrCodeGuid: string): Observable<ContratoPesquisaDto> {
    return this.http.get<ContratoPesquisaDto>(`${this.base}/contrato/${qrCodeGuid}`);
  }

  /**
   * Inicia uma sessão de pesquisa. Retorna o GUID da sessão (IdResultado)
   * que deve ser usado em todas as chamadas subsequentes.
   */
  iniciar(dto: IniciarPesquisaDto): Observable<IniciarPesquisaResultadoDto> {
    return this.http.post<IniciarPesquisaResultadoDto>(`${this.base}/iniciar`, dto);
  }

  /**
   * Salva resposta de uma pergunta individual (modo incremental).
   * Idempotente: pode ser chamado múltiplas vezes para a mesma pergunta.
   */
  responder(dto: ResponderPerguntaDto): Observable<void> {
    return this.http.post<void>(`${this.base}/responder`, dto);
  }

  /**
   * Finaliza a sessão.
   * - Incremental: apenas marca como concluída.
   * - Atômico (bulk): envia todas as respostas na mesma chamada.
   */
  finalizar(dto: FinalizarPesquisaDto): Observable<PesquisaConcluidaDto> {
    return this.http.post<PesquisaConcluidaDto>(`${this.base}/finalizar`, dto);
  }
}
