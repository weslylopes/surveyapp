import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface TipoDto {
  idTipo: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  contexto: string;
  ativo: boolean;
}

export interface TipoUpsertDto {
  idTipo: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  contexto: string;
  ativo: boolean;
}

@Injectable({ providedIn: 'root' })
export class TiposService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number, contexto?: string, somenteAtivas = true): Observable<TipoDto[]> {
    let params = new HttpParams().set('somenteAtivas', somenteAtivas);
    if (contexto && contexto.trim()) {
      params = params.set('contexto', contexto.trim());
    }

    return this.httpClient.get<TipoDto[]>(`${this.baseUrl}/filiais/${idFilial}/tipos`, { params });
  }

  criar(payload: TipoUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/tipos`, payload);
  }

  atualizar(idTipo: number, payload: TipoUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/tipos/${idTipo}`, payload);
  }

  inativar(idTipo: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/tipos/${idTipo}`);
  }
}