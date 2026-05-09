# Frontend Angular

---

## Estrutura de Diretorios

```
src/app/
+-- core/
|   +-- auth/
|   |   +-- auth.service.ts          <- Gerencia sessao (Signal-based)
|   |   +-- auth.interceptor.ts      <- Injeta Bearer token em todas as requests
|   |   +-- auth.guard.ts            <- Guard de autenticacao
|   |   +-- role.guard.ts            <- Guards por perfil
|   |   +-- auth.models.ts           <- Interfaces LoginRequest/Response/Session
|   +-- management/
|   |   +-- clientes.service.ts      <- CRUD de clientes
|   |   +-- filiais.service.ts       <- CRUD de filiais
|   |   +-- pessoas.service.ts       <- CRUD de pessoas
|   |   +-- funcoes.service.ts       <- CRUD de funcoes
|   |   +-- ordens.service.ts        <- CRUD de ordens
|   |   +-- perguntas.service.ts     <- CRUD de perguntas
|   |   +-- produtos.service.ts      <- CRUD de produtos
|   |   +-- sorteios.service.ts      <- CRUD de sorteios + participantes
|   +-- pesquisa/
|       +-- pesquisa.service.ts      <- Servico de pesquisas e execucao
|       +-- pesquisa.models.ts       <- Interfaces/DTOs de pesquisa
|
+-- layouts/
|   +-- main-layout/                 <- Layout com sidebar/navbar (backoffice)
|
+-- pages/
    +-- login/                       <- Tela de login
    +-- dashboard/                   <- Dashboard com analytics
    +-- clientes/                    <- Gestao de clientes (ADMINISTRADOR)
    +-- filiais/                     <- Gestao de filiais (MATRIZ)
    +-- pessoas/                     <- Gestao de pessoas (FILIAL)
    +-- funcoes/                     <- Gestao de funcoes (FILIAL)
    +-- perguntas/                   <- Gestao de perguntas (FILIAL)
    +-- produtos/                    <- Gestao de produtos (FILIAL)
    +-- ordens/                      <- Gestao de ordens (FILIAL)
    +-- pesquisas/                   <- Gestao de templates de pesquisa (FILIAL/MATRIZ)
    +-- sorteios/                    <- Gestao de sorteios (FILIAL/MATRIZ)
    +-- sorteios-participantes/      <- Lista de Numeros de Contribuinte coletados
    +-- pesquisa-execucao/           <- Execucao de pesquisa via QR Code (anonimo)
    |   +-- steps/
    |       +-- step-sim-nao/        <- Pergunta direta Sim/Nao
    |       +-- step-humor/          <- Selecao de emoji
    |       +-- step-estrelas/       <- Rating de estrelas
    |       +-- step-selecao-pessoa/ <- Lista de pessoas para selecionar
    |       +-- step-selecao-produto/<- Lista de produtos para selecionar
    |       +-- step-indicacao/      <- Campo de texto livre para indicacao
    |       +-- step-sorteio/        <- Coleta de Numero de Contribuinte
    +-- module-home/                 <- Pagina placeholder de modulo
```

---

## Rotas

```
/login                          <- Publica - tela de login
/pesquisa/executar/:qrCodeGuid  <- Publica/Anonima - execucao de pesquisa via QR Code
/pesquisa/executar              <- Publica/Anonima - fallback sem GUID

-- Backoffice (requer FILIAL | MATRIZ | ADMINISTRADOR) --
/dashboard                      <- Dashboard principal
/cadastros/pessoas              <- FILIAL | ADMINISTRADOR
/cadastros/funcoes              <- FILIAL | ADMINISTRADOR
/cadastros/perguntas            <- FILIAL | ADMINISTRADOR
/cadastros/produtos             <- FILIAL | ADMINISTRADOR
/operacoes/ordens               <- FILIAL | ADMINISTRADOR
/pesquisas                      <- FILIAL | ADMINISTRADOR
/sorteios                       <- FILIAL | ADMINISTRADOR
/sorteios/participantes         <- FILIAL | ADMINISTRADOR | MATRIZ
/relatorios                     <- FILIAL | ADMINISTRADOR

-- Empresa (requer MATRIZ | ADMINISTRADOR) --
/empresa/filiais                <- MATRIZ | ADMINISTRADOR

-- Admin (requer ADMINISTRADOR) --
/admin/clientes                 <- ADMINISTRADOR apenas
```

---

## Guards de Rota

| Guard | Roles permitidas | Redirecionamento se negado |
|-------|-----------------|---------------------------|
| authGuard | Qualquer autenticado | /login |
| backofficeGuard | FILIAL, MATRIZ, ADMINISTRADOR | /login |
| filialGuard | FILIAL, ADMINISTRADOR | /dashboard |
| empresaGuard | MATRIZ, ADMINISTRADOR | /dashboard |
| administradorGuard | ADMINISTRADOR | /dashboard |

---

## Configuracao da Aplicacao

```typescript
// app.config.ts
export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(
      withInterceptors([authInterceptor]),
      withInterceptorsFromDi()
    ),
    provideAnimationsAsync(),
    providePrimeNG({
      theme: { preset: Lara },
      ripple: true
    })
  ]
};
```

---

## SurveyStepFactory

O SurveyStepFactory monta dinamicamente os componentes de step
com base no TipoStep de cada PesquisaOrdemDto recebido no contrato da pesquisa.

```typescript
switch (ordem.tipoAvalia) {
  case 'SelecaoPessoa':  return StepSelecaoPessoaComponent;
  case 'SelecaoProduto': return StepSelecaoProdutoComponent;
  case 'SimNao':         return StepSimNaoComponent;
  case 'Humor':          return StepHumorComponent;
  case 'Estrelas':       return StepEstrelasComponent;
  case 'Indicacao':      return StepIndicacaoComponent;
  case 'Sorteio':        return StepSorteioComponent;
}
```

---

## Estado da Execucao de Pesquisa (Angular Signals)

```typescript
readonly idResultado = signal<string | null>(null);
readonly stepAtual = signal<number>(0);
readonly respostasLocais = signal<RespostaLocal[]>([]);  // modo bulk
readonly pessoaSelecionada = signal<number | null>(null);
readonly produtoSelecionado = signal<number | null>(null);
```

---

## Lazy Loading

Todas as paginas sao carregadas sob demanda para otimizar o bundle inicial:

```typescript
{
  path: 'cadastros/pessoas',
  canActivate: [filialGuard],
  loadComponent: () =>
    import('./pages/pessoas/pessoas.page').then(m => m.PessoasPage)
}
```
