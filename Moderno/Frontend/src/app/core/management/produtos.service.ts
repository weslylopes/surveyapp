import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ProdutoDto {
  idProduto: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  descricao: string | null;
  imagem: string | null;
  idTipo: number | null;
  nomeTipo: string | null;
  ativo: boolean;
}

export interface ProdutoUpsertDto {
  idProduto: number;
  idCliente: number;
  idFilial: number;
  nome: string | null;
  descricao: string | null;
  imagem: string | null;
  idTipo: number | null;
  ativo: boolean;
}

@Injectable({ providedIn: 'root' })
export class ProdutosService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/management`;

  listarPorFilial(idFilial: number, nome?: string): Observable<ProdutoDto[]> {
    let params = new HttpParams();
    if (nome && nome.trim()) {
      params = params.set('nome', nome.trim());
    }

    return this.httpClient.get<ProdutoDto[]>(`${this.baseUrl}/filiais/${idFilial}/produtos`, { params });
  }

  criar(payload: ProdutoUpsertDto): Observable<number> {
    return this.httpClient.post<number>(`${this.baseUrl}/produtos`, payload);
  }

  atualizar(idProduto: number, payload: ProdutoUpsertDto): Observable<number> {
    return this.httpClient.put<number>(`${this.baseUrl}/produtos/${idProduto}`, payload);
  }

  inativar(idProduto: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/produtos/${idProduto}`);
  }
}
