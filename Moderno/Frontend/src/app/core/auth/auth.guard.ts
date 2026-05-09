import { CanActivateChildFn, CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

function enforceAuthentication(targetUrl: string) {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/login'], {
    queryParams: { returnUrl: targetUrl }
  });
}

export const authGuard: CanActivateFn = (_, state) => enforceAuthentication(state.url);

export const authChildGuard: CanActivateChildFn = (childRoute, state) => {
  const nextUrl = state.url || `/${childRoute.url.map((segment) => segment.path).join('/')}`;
  return enforceAuthentication(nextUrl);
};
