import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NgClass } from '@angular/common';
import { ToolbarModule } from 'primeng/toolbar';
import { SidebarModule } from 'primeng/sidebar';
import { ButtonModule } from 'primeng/button';
import { AvatarModule } from 'primeng/avatar';
import { TagModule } from 'primeng/tag';
import { AuthService } from '../../core/auth/auth.service';

interface MenuItem {
  readonly label: string;
  readonly icon: string;
  readonly route: string;
  /** Perfis que podem ver este item. Nulo = todos os backoffice. */
  readonly roles?: string[];
}

const ALL_MENU_ITEMS: MenuItem[] = [
  { label: 'Dashboard',     icon: 'pi pi-home',        route: '/dashboard' },
  { label: 'Clientes',      icon: 'pi pi-building',    route: '/admin/clientes',              roles: ['DEVELOPER'] },
  { label: 'Filiais',       icon: 'pi pi-map-marker',  route: '/empresa/filiais',             roles: ['MATRIZ', 'DEVELOPER'] },
  { label: 'Pessoas',       icon: 'pi pi-id-card',     route: '/cadastros/pessoas',           roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Tipos',         icon: 'pi pi-sitemap',     route: '/cadastros/tipos',             roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Perguntas',     icon: 'pi pi-comment',     route: '/cadastros/perguntas',         roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Produtos',      icon: 'pi pi-box',         route: '/cadastros/produtos',          roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Pesquisas',     icon: 'pi pi-search',      route: '/pesquisas',                   roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Sorteios',      icon: 'pi pi-ticket',      route: '/sorteios',                    roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Configurador',  icon: 'pi pi-sliders-h',   route: '/operacoes/ordens',            roles: ['FILIAL', 'DEVELOPER'] },
  { label: 'Relatórios',    icon: 'pi pi-chart-line',  route: '/relatorios' }
];

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    NgClass,
    ToolbarModule,
    SidebarModule,
    ButtonModule,
    AvatarModule,
    TagModule
  ],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss'
})
export class MainLayoutComponent {
  protected readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly sidebarVisible = signal(false);
  protected readonly appTitle = 'SportAvalia';

  /** Menu filtrado pelo perfil do usuário logado */
  protected readonly menuItems = computed<MenuItem[]>(() => {
    const role = this.authService.role();
    return ALL_MENU_ITEMS.filter(item =>
      !item.roles || (role && item.roles.includes(role))
    );
  });

  protected readonly roleLabel = computed(() => {
    const r = this.authService.role();
    const labels: Record<string, string> = {
      DEVELOPER: 'Admin',
      MATRIZ: 'Empresa',
      FILIAL: 'Filial',
      AVALIACAO: 'Pesquisa'
    };
    return r ? (labels[r] ?? r) : '';
  });

  protected readonly desktopMenuClass = computed(() => ({
    'sidebar-desktop-open': !this.sidebarVisible()
  }));

  protected openSidebar(): void {
    this.sidebarVisible.set(true);
  }

  protected closeSidebar(): void {
    this.sidebarVisible.set(false);
  }

  protected logout(): void {
    this.authService.clearToken();
    this.router.navigate(['/login']).catch((error: unknown) => {
      console.error('Logout navigation failed:', error);
    });
  }
}
