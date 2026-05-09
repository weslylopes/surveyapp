import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

  const isLoginRequest = request.url.includes('/api/auth/login');
  const isSurveyExecutionRequest =
    request.url.includes('/api/pesquisas/contrato/') ||
    request.url.includes('/api/pesquisas/iniciar') ||
    request.url.includes('/api/pesquisas/responder') ||
    request.url.includes('/api/pesquisas/finalizar');

  console.log('[authInterceptor]', {
    url: request.url,
    isSurveyExecutionRequest,
    isLoginRequest,
    hasToken: !!token,
    method: request.method,
    timestamp: new Date().toISOString()
  });

  // Rotas públicas de pesquisa devem permanecer anônimas mesmo com usuário autenticado.
  if (!token || isSurveyExecutionRequest) {
    if (isSurveyExecutionRequest && token) {
      console.log('[authInterceptor] Public survey execution route - skipping Authorization header');
    }

    return next(request);
  }

  const modifiedRequest = request.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });

  console.log('[authInterceptor] Added Authorization header');

  return next(modifiedRequest).pipe(
    catchError((error) => {
      console.error('[authInterceptor] Request failed:', {
        status: error.status,
        url: request.url,
        statusText: error.statusText,
        errorMessage: error.message,
        errorResponse: error.error
      });

      // Token expirado/inválido: encerra sessão e força login apenas para rotas protegidas.
      if (error.status === 401 && !isLoginRequest && !isSurveyExecutionRequest) {
        const returnUrl = `${window.location.pathname}${window.location.search}`;
        const isAlreadyOnLogin = window.location.pathname.startsWith('/login');

        console.warn('[authInterceptor] 401 detected - clearing session and redirecting to login', {
          returnUrl,
          isAlreadyOnLogin
        });

        authService.clearToken();

        if (!isAlreadyOnLogin) {
          router
            .navigate(['/login'], { queryParams: { returnUrl } })
            .catch((navigationError: unknown) => {
              console.error('[authInterceptor] Failed to navigate to login after 401', navigationError);
            });
        }
      }

      if (error.status === 403) {
        console.error('[authInterceptor] ❌ Forbidden (403) - User may not have permission');
      }

      if (error.status === 404) {
        console.error('[authInterceptor] ❌ Not found (404) - Resource does not exist');
      }

      return throwError(() => error);
    })
  );
};
