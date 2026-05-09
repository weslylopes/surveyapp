import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface OrdemGridItemDto {
  idOrdem: number;
  idPergunta: number;
  ordem: number;
  definicao: string | null;
  texto: string | null;
  objeto: string | null;
  tipoPesquisa: string | null;
}

export interface OrdemUpsertDto {
  idOrdem: number;
  idFilial: number;
  idPergunta: number;
  definicao: string | null;
  sequencia: number;
  tipoAvalia: string | null;
  objeto: string | null;
}

@Injectable({ providedIn: 'root' })
export class OrdensService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number): Observable<OrdemGridItemDto[]> {
    return this.httpClient.get<OrdemGridItemDto[]>(`${this.baseUrl}/filiais/${idFilial}/ordens`);
  }

  criar(payload: OrdemUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/ordens`, payload);
  }

  atualizar(idOrdem: number, payload: OrdemUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/ordens/${idOrdem}`, payload);
  }

  remover(idOrdem: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/ordens/${idOrdem}`);
  }
}
