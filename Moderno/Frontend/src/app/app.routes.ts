import { Routes } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { authChildGuard, authGuard } from './core/auth/auth.guard';
import { anyAuthGuard, backofficeGuard, developerGuard, empresaGuard, filialGuard } from './core/auth/role.guard';

export const routes: Routes = [
  // ── Rota pública: login ─────────────────────────────────────────────────
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login.page').then((m) => m.LoginPage)
  },

  // ── Rotas AVALIACAO: execução de pesquisa via QR Code (anônimo, sem autenticação) ────
  {
    path: 'pesquisa/executar/:qrCodeGuid',
    loadComponent: () =>
      import('./pages/pesquisa-execucao/pesquisa-execucao.page').then((m) => m.PesquisaExecucaoPage)
  },
  // Fallback sem GUID: redireciona ao login ou exibe erro
  {
    path: 'pesquisa/executar',
    loadComponent: () =>
      import('./pages/pesquisa-execucao/pesquisa-execucao.page').then((m) => m.PesquisaExecucaoPage)
  },

  // ── Rotas de Backoffice (FILIAL, MATRIZ, DEVELOPER) ────────────────────
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard, backofficeGuard],
    canActivateChild: [authChildGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadComponent: () => import('./pages/dashboard/dashboard.page').then((m) => m.DashboardPage)
      },
      {
        path: 'cadastros',
        pathMatch: 'full',
        redirectTo: 'cadastros/funcionarios'
      },
      {
        path: 'cadastros/funcionarios',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/funcionarios/funcionarios.page').then((m) => m.FuncionariosPage)
      },
      {
        path: 'cadastros/funcoes',
        canActivate: [filialGuard],
        loadComponent: () => import('./pages/funcoes/funcoes.page').then((m) => m.FuncoesPage)
      },
      {
        path: 'cadastros/perguntas',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/perguntas/perguntas.page').then((m) => m.PerguntasPage)
      },
      {
        path: 'operacoes',
        pathMatch: 'full',
        redirectTo: 'operacoes/ordens'
      },
      {
        path: 'operacoes/ordens',
        canActivate: [filialGuard],
        loadComponent: () => import('./pages/ordens/ordens.page').then((m) => m.OrdensPage)
      },
      // ── Gestão de Pesquisas (novo módulo) ────────────────────────────────
      {
        path: 'pesquisas',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/pesquisas/pesquisas.page').then((m) => m.PesquisasPage)
      },
      {
        path: 'relatorios',
        canActivate: [filialGuard],
        data: { title: 'Relatorios' },
        loadComponent: () =>
          import('./pages/module-home/module-home.page').then((m) => m.ModuleHomePage)
      },
      // ── Gestão Admin (DEVELOPER) ─────────────────────────────────────────
      {
        path: 'admin/clientes',
        canActivate: [developerGuard],
        loadComponent: () =>
          import('./pages/clientes/clientes.page').then((m) => m.ClientesPage)
      },
      // ── Gestão Empresa (MATRIZ + DEVELOPER) ──────────────────────────────
      {
        path: 'empresa/filiais',
        canActivate: [empresaGuard],
        loadComponent: () =>
          import('./pages/filiais/filiais.page').then((m) => m.FiliaisPage)
      }
    ]
  },
  {
    path: '**',
    redirectTo: ''
  }
];
