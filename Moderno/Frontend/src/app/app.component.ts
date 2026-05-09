import { computed, Component, inject, OnDestroy } from '@angular/core';
import { NavigationEnd, NavigationStart, Router, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthService } from './core/auth/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  private readonly navigationSubscription: Subscription;

  protected readonly isAccessTypeValid = computed(() => {
    if (!this.authService.isAuthenticated()) {
      return true;
    }

    const accessType = this.authService.role();
    return ['DEVELOPER', 'MATRIZ', 'FILIAL', 'AVALIACAO'].includes(accessType ?? '');
  });

  constructor() {
    console.log('[AppComponent] 🚀 Initializing...');
    console.log('[AppComponent] Current URL on init:', this.router.url);
    console.log('[AppComponent] Browser pathname on init:', window.location.pathname);

    this.navigationSubscription = this.router.events.subscribe((event) => {
      if (event instanceof NavigationStart) {
        console.log('[AppComponent] NavigationStart:', {
          url: event.url,
          id: event.id,
          timestamp: new Date().toISOString()
        });
      }

      if (event instanceof NavigationEnd) {
        console.log('[AppComponent] ✅ NavigationEnd:', {
          url: event.url,
          urlAfterRedirects: event.urlAfterRedirects,
          id: event.id,
          timestamp: new Date().toISOString()
        });
        this.applyAccessTypeRouting(event.urlAfterRedirects);
      }
    });
  }

  ngOnDestroy(): void {
    this.navigationSubscription.unsubscribe();
  }

  protected logout(): void {
    this.authService.clearToken();
    this.router.navigateByUrl('/login').catch((error: unknown) => {
      console.error('Navigation to login after invalid access type failed:', error);
    });
  }

  private applyAccessTypeRouting(currentUrl: string): void {
    console.log('[applyAccessTypeRouting] Called with URL:', currentUrl);
    const browserPath = window.location.pathname;
    console.log('[applyAccessTypeRouting] Browser pathname:', browserPath);
    
    // NUNCA redirecionar de rotas de pesquisa (anônimas e sem autenticação)
    if (currentUrl.includes('/pesquisa/executar') || browserPath.includes('/pesquisa/executar')) {
      console.log('[applyAccessTypeRouting] ✅ Survey route detected - BLOCKING REDIRECT');
      return;
    }
    
    const isAuthenticated = this.authService.isAuthenticated();
    console.log('[applyAccessTypeRouting] Is authenticated?', isAuthenticated);
    
    if (!isAuthenticated) {
      console.log('[applyAccessTypeRouting] Not authenticated - returning early');
      return;
    }

    const urlPath = currentUrl.split('?')[0] || '/';
    const targetHomeRoute = this.resolveHomeRouteByAccessType();
    
    console.log('[applyAccessTypeRouting] URL path:', urlPath, '| Target route:', targetHomeRoute);

    const shouldRedirectFromPublicEntry = urlPath === '/' || urlPath === '/login';
    const shouldRedirectMatrizDashboard = this.authService.isEmpresa() && urlPath === '/dashboard';

    console.log('[applyAccessTypeRouting] shouldRedirectFromPublicEntry?', shouldRedirectFromPublicEntry);
    console.log('[applyAccessTypeRouting] shouldRedirectMatrizDashboard?', shouldRedirectMatrizDashboard);

    if (!shouldRedirectFromPublicEntry && !shouldRedirectMatrizDashboard) {
      console.log('[applyAccessTypeRouting] No redirect needed - exiting');
      return;
    }

    if (urlPath === targetHomeRoute) {
      console.log('[applyAccessTypeRouting] Already at target route - exiting');
      return;
    }

    console.log('[applyAccessTypeRouting] ⚠️ PERFORMING REDIRECT to:', targetHomeRoute);
    this.router.navigateByUrl(targetHomeRoute).catch((error: unknown) => {
      console.error('[applyAccessTypeRouting] Role-based navigation failed:', error);
    });
  }

  private resolveHomeRouteByAccessType(): string {
    const role = this.authService.role();
    console.log('[resolveHomeRouteByAccessType] User role:', role);
    
    if (this.authService.isAvaliacao()) {
      console.log('[resolveHomeRouteByAccessType] → AVALIACAO: returning /pesquisa/executar');
      return '/pesquisa/executar';
    }

    if (this.authService.isEmpresa()) {
      console.log('[resolveHomeRouteByAccessType] → EMPRESA: returning /empresa/filiais');
      return '/empresa/filiais';
    }

    if (this.authService.isDeveloper()) {
      console.log('[resolveHomeRouteByAccessType] → DEVELOPER: returning /admin/clientes');
      return '/admin/clientes';
    }

    if (this.authService.isFilial()) {
      console.log('[resolveHomeRouteByAccessType] → FILIAL: returning /cadastros/funcionarios');
      return '/cadastros/funcionarios';
    }

    console.log('[resolveHomeRouteByAccessType] → DEFAULT: returning /dashboard');
    return '/dashboard';
  }
}
