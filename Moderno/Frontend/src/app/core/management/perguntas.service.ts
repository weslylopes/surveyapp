import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PerguntaDto {
  idPergunta: number;
  idFilial: number;
  html: string | null;
  descricao: string | null;
}

export interface PerguntaUpsertDto {
  idPergunta: number;
  idFilial: number;
  html: string | null;
  descricao: string | null;
}

@Injectable({ providedIn: 'root' })
export class PerguntasService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number): Observable<PerguntaDto[]> {
    return this.httpClient.get<PerguntaDto[]>(`${this.baseUrl}/filiais/${idFilial}/perguntas`);
  }

  criar(payload: PerguntaUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/perguntas`, payload);
  }

  atualizar(idPergunta: number, payload: PerguntaUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/perguntas/${idPergunta}`, payload);
  }

  remover(idPergunta: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/perguntas/${idPergunta}`);
  }
}
