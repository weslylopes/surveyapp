import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface FilialDto {
  idFilial: number;
  idCliente: number;
  razaoSocial: string | null;
  nomeFantasia: string | null;
  ramoAtividade: string | null;
  endereco: string | null;
  bairro: string | null;
  cidade: string | null;
  rg: string | null;
  cpfCnpj: string | null;
  dataCadastro: string;
  status: string | null;
  numero: string | null;
  estado: string | null;
  terminal: string | null;
  ipServidor: string | null;
  porta: string | null;
}

export interface FilialUpsertDto {
  idFilial: number;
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
  numero: string | null;
  estado: string | null;
  fonte: string | null;
  loopImport: string | null;
  loopExport: string | null;
  timeImport: string | null;
  timeExport: string | null;
  terminal: string | null;
}

export interface LoginAvaliacaoCreateDto {
  login: string;
  senha: string;
  confirmarSenha: string;
  idFilial: number;
  idCliente: number;
}

export interface LoginCreatedDto {
  idLogin: number;
  loginNome: string;
  tipoAcesso: string;
  idFilial: number | null;
  idCliente: number | null;
}

@Injectable({ providedIn: 'root' })
export class FiliaisService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/management`;

  listarPorCliente(idCliente: number): Observable<FilialDto[]> {
    return this.http.get<FilialDto[]>(`${this.base}/clientes/${idCliente}/filiais`);
  }

  obterPorId(idFilial: number): Observable<FilialDto> {
    return this.http.get<FilialDto>(`${this.base}/filiais/${idFilial}`);
  }

  criar(dto: FilialUpsertDto): Observable<number> {
    return this.http.post<number>(`${this.base}/filiais`, dto);
  }

  atualizar(idFilial: number, dto: FilialUpsertDto): Observable<number> {
    return this.http.put<number>(`${this.base}/filiais/${idFilial}`, dto);
  }

  criarLoginAvaliacao(dto: LoginAvaliacaoCreateDto): Observable<LoginCreatedDto> {
    return this.http.post<LoginCreatedDto>(`${this.base}/logins/avaliacao`, dto);
  }
}
