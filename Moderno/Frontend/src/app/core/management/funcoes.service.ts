import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface FuncaoDto {
  idFuncao: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  inativo: boolean;
}

export interface FuncaoUpsertDto {
  idFuncao: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  inativo: boolean;
}

@Injectable({ providedIn: 'root' })
export class FuncoesService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number, somenteAtivas = false): Observable<FuncaoDto[]> {
    const params = new HttpParams().set('somenteAtivas', somenteAtivas);
    return this.httpClient.get<FuncaoDto[]>(`${this.baseUrl}/filiais/${idFilial}/funcoes`, { params });
  }

  criar(payload: FuncaoUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/funcoes`, payload);
  }

  atualizar(idFuncao: number, payload: FuncaoUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/funcoes/${idFuncao}`, payload);
  }

  inativar(idFuncao: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/funcoes/${idFuncao}`);
  }
}
