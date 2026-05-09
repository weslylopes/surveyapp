import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ClienteDto {
  idCliente: number;
  razaoSocial: string | null;
  nomeFantasia: string | null;
  ramoAtividade: string | null;
  endereco: string | null;
  bairro: string | null;
  cidade: string | null;
  login: string | null;
  rg: string | null;
  cpfCnpj: string | null;
  dataCadastro: string;
  status: string | null;
  foto: string | null;
  estado: string | null;
  ipServidor: string | null;
  porta: string | null;
}

export interface ClienteUpsertDto {
  idCliente: number;
  razaoSocial: string | null;
  nomeFantasia: string | null;
  ramoAtividade: string | null;
  endereco: string | null;
  bairro: string | null;
  cidade: string | null;
  login: string | null;
  senha: string | null;
  rg: string | null;
  cpfCnpj: string | null;
  dataCadastro: string;
  status: string | null;
  foto: string | null;
  estado: string | null;
  ipServidor: string | null;
  porta: string | null;
}

@Injectable({ providedIn: 'root' })
export class ClientesService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/management`;

  listar(): Observable<ClienteDto[]> {
    return this.http.get<ClienteDto[]>(`${this.base}/clientes`);
  }

  obterPorId(idCliente: number): Observable<ClienteDto> {
    return this.http.get<ClienteDto>(`${this.base}/clientes/${idCliente}`);
  }

  criar(dto: ClienteUpsertDto): Observable<number> {
    return this.http.post<number>(`${this.base}/clientes`, dto);
  }

  atualizar(idCliente: number, dto: ClienteUpsertDto): Observable<number> {
    return this.http.put<number>(`${this.base}/clientes/${idCliente}`, dto);
  }
}
