export interface LoginRequest {
  Login: string;
  Senha: string;
}

export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  idLogin: number | null;
  tipoAcesso: string | null;
  idFilial: number | null;
  idCliente: number | null;
}

export interface AuthSession {
  token: string;
  tokenType: string;
  expiresIn: number;
  idLogin: number | null;
  tipoAcesso: string | null;
  idFilial: number | null;
  idCliente: number | null;
}
