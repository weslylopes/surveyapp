import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PessoaDto {
  idPessoa: number;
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
  idTipo: number | null;
  nomeTipo: string | null;
  horaEntrada: string | null;
  horaSaida: string | null;
  imgText: string | null;
  status: string | null;
  deletado: boolean;
}

export interface PessoaUpsertDto {
  idPessoa: number;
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
  idTipo: number | null;
  horaEntrada: string | null;
  horaSaida: string | null;
  imgText: string | null;
  status: string | null;
}

@Injectable({ providedIn: 'root' })
export class PessoasService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number, nome?: string): Observable<PessoaDto[]> {
    let params = new HttpParams();
    if (nome && nome.trim()) {
      params = params.set('nome', nome.trim());
    }

    return this.httpClient.get<PessoaDto[]>(`${this.baseUrl}/filiais/${idFilial}/pessoas`, { params });
  }

  criar(payload: PessoaUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/pessoas`, payload);
  }

  atualizar(idPessoa: number, payload: PessoaUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/pessoas/${idPessoa}`, payload);
  }

  inativar(idPessoa: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/pessoas/${idPessoa}`);
  }
}