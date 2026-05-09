# Autenticacao, Perfis e Multi-Tenant

---

## Perfis de Acesso (Roles)

| Role | Descricao | Acesso |
|------|-----------|--------|
| ADMINISTRADOR | Administrador global do sistema | Tudo, sem filtro de tenant |
| MATRIZ | Gestor da empresa (cliente) | Dados filtrados por IdCliente |
| FILIAL | Operador da filial | Dados filtrados por IdFilial |

Toda execucao de pesquisa e completamente anonima.
Qualquer pessoa com acesso a URL do QR Code pode responder sem autenticacao ou credencial.

---

## Fluxo de Autenticacao JWT

```
Frontend                              Backend
--------                              -------
POST /api/auth/login
{ Login, Senha }          -------->   AuthController
                                           |
                                      valida credenciais
                                           |
                                      JwtTokenFactory
                                      gera JWT com claims:
                                      - role (ADMINISTRADOR/MATRIZ/FILIAL)
                                      - idFilial
                                      - idCliente
                          <--------
{ accessToken, tokenType,
  expiresIn, tipoAcesso,
  idFilial, idCliente }

Armazena em localStorage
chave: sportavalia.auth

Proximas requests:
Authorization: Bearer <token>  -----> API (rotas protegidas)
```

---

## Sessao no Frontend

```typescript
interface AuthSession {
  token: string;
  tokenType: string;
  expiresIn: number;
  idLogin: number | null;
  tipoAcesso: string | null;  // 'ADMINISTRADOR' | 'MATRIZ' | 'FILIAL'
  idFilial: number | null;
  idCliente: number | null;
}
```

O AuthService usa Angular Signals para estado reativo:

```typescript
readonly isAuthenticated = computed(() => Boolean(this.sessionState()?.token));
readonly role = computed(() => this.sessionState()?.tipoAcesso ?? null);
readonly isAdministrador = computed(() => this.sessionState()?.tipoAcesso === 'ADMINISTRADOR');
readonly isEmpresa = computed(() => this.sessionState()?.tipoAcesso === 'MATRIZ');
readonly isFilial = computed(() => this.sessionState()?.tipoAcesso === 'FILIAL');
```

---

## Politicas de Autorizacao (Backend)

| Policy | Roles incluidas | Uso |
|--------|-----------------|-----|
| Backoffice | FILIAL, MATRIZ, ADMINISTRADOR | ManagementController, AnalyticsController, PesquisaController (gestao) |
| AnyAuthenticated | Qualquer autenticado | Endpoints internos que requerem sessao |
| AllowAnonymous | Sem autenticacao | Login, contrato/iniciar/responder/finalizar pesquisa (QR Code) |

Configuracao no Program.cs:

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Backoffice",
        policy => policy.RequireRole("FILIAL", "MATRIZ", "ADMINISTRADOR"));
    options.AddPolicy("AnyAuthenticated",
        policy => policy.RequireAuthenticatedUser());
});
```

---

## Isolamento Multi-Tenant (Global Query Filters)

O AppDbContext aplica filtros automaticos com base no perfil do usuario autenticado.
O ITenantContext e injetado no DbContext e fornece IdFilial, IdCliente e IsAdmin.

```
ADMINISTRADOR  -->  Sem filtro (acesso total)
MATRIZ         -->  WHERE id_cliente = {idCliente}
FILIAL         -->  WHERE id_filial = {idFilial}
```

### Entidades filtradas por FILIAL

- Filial WHERE idfilial = {filialId}
- Pessoa WHERE idfilial = {filialId}
- Funcao WHERE idfilial = {filialId}
- Pergunta WHERE idfilial = {filialId}
- Ordem WHERE idfilial = {filialId}
- Pesquisa WHERE id_filial = {filialId} OR id_filial IS NULL (herda default da empresa)
- ConfiguracaoPesquisaFilial WHERE id_filial = {filialId}
- ResultadoPesquisa WHERE id_filial = {filialId}

### Entidades filtradas por MATRIZ (IdCliente)

- Filial WHERE id_cliente = {clienteId}
- Pessoa WHERE idcliente = {clienteId}
- Funcao WHERE idcliente = {clienteId}
- Pesquisa WHERE id_cliente = {clienteId}
- ResultadoPesquisa WHERE id_cliente = {clienteId}
- Principal WHERE id_cliente = {clienteId}
- Promocao WHERE id_cliente = {clienteId}

---

## Bypass de Tenant para Execucao Anonima

O SurveyExecutionBypassMiddleware detecta rotas de execucao de pesquisa e marca
o contexto HTTP para que o TenantContext nao aplique filtros de tenant:

```
Rotas com bypass:
/api/pesquisas/contrato/{guid}
/api/pesquisas/iniciar
/api/pesquisas/responder
/api/pesquisas/finalizar
```

---

## Redirecionamento Apos Login por Perfil

| Perfil | Rota inicial |
|--------|-------------|
| ADMINISTRADOR | /admin/clientes |
| MATRIZ | /empresa/filiais |
| FILIAL | /cadastros/pessoas |

```
/login
  |
  v
Verifica tipoAcesso
  |              |           |
ADMINISTRADOR  MATRIZ      FILIAL
  |              |           |
  v              v           v
/admin/      /empresa/  /cadastros/
clientes      filiais    pessoas
```
