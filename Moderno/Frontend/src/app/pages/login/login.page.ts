import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { ButtonModule } from 'primeng/button';
import { MessageModule } from 'primeng/message';
import { AuthService } from '../../core/auth/auth.service';
import { AuthApiService } from '../../core/auth/auth-api.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CardModule,
    InputTextModule,
    PasswordModule,
    ButtonModule,
    MessageModule
  ],
  templateUrl: './login.page.html',
  styleUrl: './login.page.scss'
})
export class LoginPage {
  private readonly authService = inject(AuthService);
  private readonly authApiService = inject(AuthApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly loginName = signal('');
  protected readonly password = signal('');
  protected readonly loading = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected login(): void {
    if (!this.loginName().trim() || !this.password().trim()) {
      this.errorMessage.set('Informe login e senha para continuar.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);

    this.authApiService
      .login({
        Login: this.loginName().trim(),
        Senha: this.password().trim()
      })
      .pipe(
        finalize(() => {
          this.loading.set(false);
        })
      )
      .subscribe({
        next: (response) => {
          this.authService.setSession(response);

          // Perfil AVALIACAO: vai para returnUrl (geralmente /pesquisa/executar/:guid)
          // ou para a rota padrão do perfil. Nunca para /dashboard.
          const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
          const destino = this.resolveSafeReturnUrl(returnUrl);

          this.router.navigateByUrl(destino).catch((error: unknown) => {
            console.error('Navigation after login failed:', error);
            this.errorMessage.set('Nao foi possivel redirecionar apos o login.');
          });
        },
        error: (error: unknown) => {
          if (error instanceof HttpErrorResponse) {
            if (error.status === 401) {
              this.errorMessage.set('Login ou senha invalidos.');
              return;
            }

            if (error.status === 0) {
              this.errorMessage.set('Nao foi possivel conectar a API de autenticacao.');
              return;
            }

            if (typeof error.error === 'string' && error.error.trim()) {
              this.errorMessage.set(error.error);
              return;
            }
          }

          this.errorMessage.set('Nao foi possivel concluir o login.');
        }
      });
  }

  private resolveSafeReturnUrl(returnUrl: string | null): string {
    if (!returnUrl) {
      return this.authService.defaultRoute();
    }

    // Aceita apenas rotas internas relativas ao app.
    if (returnUrl.startsWith('/') && !returnUrl.startsWith('//')) {
      return returnUrl;
    }

    return this.authService.defaultRoute();
  }
}
