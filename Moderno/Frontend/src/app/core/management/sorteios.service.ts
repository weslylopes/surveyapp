import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SorteioDto {
  idSorteio: number;
  idCliente: number;
  idFilial: number;
  titulo: string | null;
  descricao: string | null;
  imagem: string | null;
  labelCampo: string | null;
  tipoCampo: string | null;
  ativo: boolean;
  dataCriacao: string | null;
}

export interface SorteioUpsertDto {
  idSorteio: number;
  idCliente: number;
  idFilial: number;
  titulo: string | null;
  descricao: string | null;
  imagem: string | null;
  labelCampo: string | null;
  tipoCampo: string | null;
  ativo: boolean;
}

export interface ParticipanteSorteioDto {
  idParticipante: number;
  idSorteio: number;
  tituloSorteio: string | null;
  idPesquisa: string | null;
  nomePesquisa: string | null;
  idFilial: number;
  nomeFilial: string | null;
  idResultado: string | null;
  numeroContribuinte: string | null;
  dataParticipacao: string | null;
}

@Injectable({ providedIn: 'root' })
export class SorteiosService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number): Observable<SorteioDto[]> {
    return this.httpClient.get<SorteioDto[]>(`${this.baseUrl}/filiais/${idFilial}/sorteios`);
  }

  criar(payload: SorteioUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/sorteios`, payload);
  }

  atualizar(idSorteio: number, payload: SorteioUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/sorteios/${idSorteio}`, payload);
  }

  inativar(idSorteio: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/sorteios/${idSorteio}`);
  }

  listarParticipantesPorFilial(idFilial: number, params?: {
    idSorteio?: number;
    dataInicio?: string;
    dataFim?: string;
  }): Observable<ParticipanteSorteioDto[]> {
    let httpParams = new HttpParams();
    if (params?.idSorteio) httpParams = httpParams.set('idSorteio', params.idSorteio);
    if (params?.dataInicio) httpParams = httpParams.set('dataInicio', params.dataInicio);
    if (params?.dataFim) httpParams = httpParams.set('dataFim', params.dataFim);

    return this.httpClient.get<ParticipanteSorteioDto[]>(
      `${this.baseUrl}/filiais/${idFilial}/sorteios/participantes`,
      { params: httpParams }
    );
  }

  listarParticipantesPorCliente(idCliente: number, params?: {
    idSorteio?: number;
    dataInicio?: string;
    dataFim?: string;
  }): Observable<ParticipanteSorteioDto[]> {
    let httpParams = new HttpParams();
    if (params?.idSorteio) httpParams = httpParams.set('idSorteio', params.idSorteio);
    if (params?.dataInicio) httpParams = httpParams.set('dataInicio', params.dataInicio);
    if (params?.dataFim) httpParams = httpParams.set('dataFim', params.dataFim);

    return this.httpClient.get<ParticipanteSorteioDto[]>(
      `${this.baseUrl}/clientes/${idCliente}/sorteios/participantes`,
      { params: httpParams }
    );
  }
}
