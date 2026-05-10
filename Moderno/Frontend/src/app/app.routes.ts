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
        redirectTo: 'cadastros/pessoas'
      },
      {
        path: 'cadastros/pessoas',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/pessoas/pessoas.page').then((m) => m.PessoasPage)
      },
      {
        path: 'cadastros/produtos',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/produtos/produtos.page').then((m) => m.ProdutosPage)
      },
      {
        path: 'cadastros/tipos',
        canActivate: [filialGuard],
        loadComponent: () => import('./pages/tipos/tipos.page').then((m) => m.TiposPage)
      },
      {
        path: 'sorteios',
        canActivate: [filialGuard],
        loadComponent: () => import('./pages/sorteios/sorteios.page').then((m) => m.SorteiosPage)
      },
      {
        path: 'sorteios/participantes',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/sorteios-participantes/sorteios-participantes.page').then(
            (m) => m.SorteiosParticipantesPage
          )
      },
      {
        path: 'cadastros/funcionarios',
        pathMatch: 'full',
        redirectTo: 'cadastros/pessoas'
      },
      {
        path: 'cadastros/funcoes',
        pathMatch: 'full',
        redirectTo: 'cadastros/tipos'
      },
      {
        path: 'cadastros/produto',
        pathMatch: 'full',
        redirectTo: 'cadastros/produtos'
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
        path: 'pesquisas/nova',
        canActivate: [filialGuard],
        loadComponent: () =>
          import('./pages/pesquisas/pesquisa-wizard/pesquisa-wizard.component').then(
            (m) => m.PesquisaWizardComponent
          )
      },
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
