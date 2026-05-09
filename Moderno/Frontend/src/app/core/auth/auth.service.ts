import { computed, Injectable, signal } from '@angular/core';
import { AuthSession, LoginResponse } from './auth.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly authStorageKey = 'sportavalia.auth';
  private readonly sessionState = signal<AuthSession | null>(this.readSessionFromStorage());

  readonly session = computed(() => this.sessionState());
  readonly token = computed(() => this.sessionState()?.token ?? null);
  readonly isAuthenticated = computed(() => Boolean(this.sessionState()?.token));
  readonly role = computed(() => this.sessionState()?.tipoAcesso ?? null);

  // ── Helpers de perfil — usados por guards e componentes ───────────────
  readonly isDeveloper = computed(() => this.sessionState()?.tipoAcesso === 'DEVELOPER');
  readonly isEmpresa = computed(() => this.sessionState()?.tipoAcesso === 'MATRIZ');
  readonly isFilial = computed(() => this.sessionState()?.tipoAcesso === 'FILIAL');
  readonly isAvaliacao = computed(() => this.sessionState()?.tipoAcesso === 'AVALIACAO');
  readonly isBackoffice = computed(() =>
    ['FILIAL', 'MATRIZ', 'DEVELOPER'].includes(this.sessionState()?.tipoAcesso ?? '')
  );
  readonly isMatriz = computed(() =>
    ['MATRIZ', 'DEVELOPER'].includes(this.sessionState()?.tipoAcesso ?? '')
  );

  /** Rota padrão após login baseada no perfil */
  defaultRoute(): string {
    if (this.isAvaliacao()) {
      return '/pesquisa/executar';
    }

    if (this.isEmpresa()) {
      return '/empresa/filiais';
    }

    if (this.isDeveloper()) {
      return '/admin/clientes';
    }

    if (this.isFilial()) {
      return '/cadastros/funcionarios';
    }

    return '/dashboard';
  }

  getToken(): string | null {
    return this.sessionState()?.token ?? null;
  }

  setSession(response: LoginResponse): void {
    const session: AuthSession = {
      token: response.accessToken,
      tokenType: response.tokenType,
      expiresIn: response.expiresIn,
      idLogin: response.idLogin,
      tipoAcesso: response.tipoAcesso,
      idFilial: response.idFilial,
      idCliente: response.idCliente
    };

    this.sessionState.set(session);

    if (typeof window !== 'undefined') {
      window.localStorage.setItem(this.authStorageKey, JSON.stringify(session));
    }
  }

  clearToken(): void {
    this.sessionState.set(null);

    if (typeof window !== 'undefined') {
      window.localStorage.removeItem(this.authStorageKey);
    }
  }

  private readSessionFromStorage(): AuthSession | null {
    if (typeof window === 'undefined') {
      return null;
    }

    const rawSession = window.localStorage.getItem(this.authStorageKey);
    if (!rawSession) {
      return null;
    }

    try {
      return JSON.parse(rawSession) as AuthSession;
    } catch {
      window.localStorage.removeItem(this.authStorageKey);
      return null;
    }
  }
}
