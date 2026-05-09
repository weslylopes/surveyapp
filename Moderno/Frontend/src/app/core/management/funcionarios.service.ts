import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface FuncionarioDto {
  idFuncionario: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  sobrenome: string | null;
  profissao: string | null;
  endereco: string | null;
  bairro: string | null;
  cidade: string | null;
  rg: string | null;
  cpf: string | null;
  dataNascimento: string;
  foto: string | null;
  estado: string | null;
  funcao: string | null;
  horaEntrada: string | null;
  horaSaida: string | null;
  imgText: string | null;
  status: string | null;
  deletado: boolean;
}

export interface FuncionarioUpsertDto {
  idFuncionario: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  sobrenome: string | null;
  profissao: string | null;
  endereco: string | null;
  bairro: string | null;
  cidade: string | null;
  rg: string | null;
  cpf: string | null;
  dataNascimento: string;
  foto: string | null;
  estado: string | null;
  funcao: string | null;
  horaEntrada: string | null;
  horaSaida: string | null;
  imgText: string | null;
  status: string | null;
}

@Injectable({ providedIn: 'root' })
export class FuncionariosService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number, nome?: string): Observable<FuncionarioDto[]> {
    let params = new HttpParams();
    if (nome && nome.trim()) {
      params = params.set('nome', nome.trim());
    }

    return this.httpClient.get<FuncionarioDto[]>(`${this.baseUrl}/filiais/${idFilial}/funcionarios`, { params });
  }

  criar(payload: FuncionarioUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/funcionarios`, payload);
  }

  atualizar(idFuncionario: number, payload: FuncionarioUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/funcionarios/${idFuncionario}`, payload);
  }

  inativar(idFuncionario: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/funcionarios/${idFuncionario}`);
  }
}
