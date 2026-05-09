import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

type Role = 'DEVELOPER' | 'MATRIZ' | 'FILIAL' | 'AVALIACAO';

function hasAnyRole(role: string | null, allowedRoles: Role[]): boolean {
  return role ? allowedRoles.includes(role as Role) : false;
}

/**
 * Guard de perfil Backoffice (FILIAL, MATRIZ, DEVELOPER).
 * Redireciona AVALIACAO para /pesquisa/executar e não-autenticados para /login.
 */
export const backofficeGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  console.log('[backofficeGuard] Checking access for:', state.url);

  if (!auth.isAuthenticated()) {
    console.log('[backofficeGuard] ⚠️ Not authenticated - redirecting to /login');
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  const role = auth.role();
  console.log('[backofficeGuard] User role:', role);

  if (auth.isAvaliacao()) {
    console.log('[backofficeGuard] ⚠️ AVALIACAO role - redirecting to /pesquisa/executar');
    return router.createUrlTree(['/pesquisa/executar']);
  }

  console.log('[backofficeGuard] ✅ Allowed - Backoffice role detected');
  return true;
};

/**
 * Guard exclusivo para o perfil AVALIACAO.
 * Redireciona outros perfis para /dashboard.
 */
export const avaliacaoGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  if (!auth.isAvaliacao()) {
    return router.createUrlTree(['/dashboard']);
  }

  return true;
};

/**
 * Guard que aceita qualquer perfil autenticado.
 */
export const anyAuthGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  return true;
};

/**
 * Guard para funcionalidades operacionais da Filial.
 * Também permite DEVELOPER para suporte/diagnóstico.
 */
export const filialGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  console.log('[filialGuard] Checking access for:', state.url);

  if (!auth.isAuthenticated()) {
    console.log('[filialGuard] ⚠️ Not authenticated - redirecting to /login');
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  const role = auth.role();
  console.log('[filialGuard] User role:', role);

  if (!hasAnyRole(auth.role(), ['FILIAL', 'DEVELOPER'])) {
    console.log('[filialGuard] ⚠️ User is not FILIAL or DEVELOPER - redirecting to /dashboard');
    return router.createUrlTree(['/dashboard']);
  }

  console.log('[filialGuard] ✅ Allowed - Appropriate role detected');
  return true;
};

/**
 * Guard para rotas administrativas de empresa (MATRIZ).
 * Também permite DEVELOPER para gestão global.
 */
export const empresaGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  if (!hasAnyRole(auth.role(), ['MATRIZ', 'DEVELOPER'])) {
    return router.createUrlTree(['/dashboard']);
  }

  return true;
};

/**
 * Guard exclusivo para DEVELOPER.
 * Apenas o perfil de administrador global pode acessar.
 */
export const developerGuard: CanActivateFn = (_, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
  }

  if (!hasAnyRole(auth.role(), ['DEVELOPER'])) {
    return router.createUrlTree(['/dashboard']);
  }

  return true;
};
