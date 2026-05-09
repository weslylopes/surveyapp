# Arquitetura do Sistema

---

## Visao Geral

```
+---------------------------------------------------------------------+
|                        SISTEMA MODERNO                              |
|                                                                     |
|   +----------------------+        +------------------------------+  |
|   |   FRONTEND           |        |   BACKEND                    |  |
|   |   Angular 18         |<------>|   ASP.NET Core 8 + EF Core   |  |
|   |   PrimeNG / PrimeFlex|  HTTP  |   Clean Architecture         |  |
|   |   TypeScript         |  JWT   |   SQL Server                 |  |
|   +----------------------+        +------------------------------+  |
+---------------------------------------------------------------------+
```

---

## Camadas do Backend

```
Backend/
+-- Api/            <- Apresentacao: Controllers, Middleware, JWT, Swagger
+-- Application/    <- Aplicacao: Services, DTOs, DI Extensions
+-- Domain/         <- Dominio: Entities, Interfaces, AppDbContext
+-- Infrastructure/ <- Infraestrutura: TenantContext, Migrations, Extensions
```

Dependencias entre camadas:

```
Api --> Application --> Domain <-- Infrastructure
```

- Api depende de Application (injeta servicos via DI)
- Application depende de Domain (usa entidades e interfaces)
- Infrastructure implementa interfaces do Domain (inversao de dependencia)
- Api nao conhece Infrastructure diretamente

---

## Tecnologias

### Backend

| Tecnologia | Versao | Uso |
|------------|--------|-----|
| ASP.NET Core | 8 | Web API REST |
| Entity Framework Core | 8 | ORM Code First |
| SQL Server | 2019+ | Banco de dados |
| JWT Bearer | - | Autenticacao stateless |
| Swagger / OpenAPI | - | Documentacao da API |

### Frontend

| Tecnologia | Versao | Uso |
|------------|--------|-----|
| Angular | 18 | Framework SPA |
| PrimeNG | 17+ | Componentes UI |
| PrimeFlex | 3+ | Utilitarios CSS |
| TypeScript | 5+ | Linguagem tipada |
| Angular Signals | - | Estado reativo |
| Lazy Loading | - | Carregamento sob demanda |

---

## Padroes de Projeto

| Padrao | Onde e usado |
|--------|--------------|
| Clean Architecture | Separacao Api / Application / Domain / Infrastructure |
| Repository Pattern | Acesso a dados via DbContext + EF Core |
| Multi-Tenant | Global Query Filters no AppDbContext por perfil |
| Factory Pattern | SurveyStepFactory monta steps dinamicamente por TipoStep |
| Interceptor Pattern | authInterceptor injeta JWT em todas as requests HTTP |
| Guard Pattern | Guards de rota por perfil no Angular |
| Signal-based State | AuthService usa Angular Signals para estado reativo |
| Soft Delete | Pessoas, funcoes, produtos e pesquisas usam flag deletado/ativa |
| Bypass Middleware | SurveyExecutionBypassMiddleware ignora tenant filter nas rotas anonimas |

---

## Configuracao de Ambiente

### Backend - appsettings.json

```json
{
  "Jwt": {
    "Key": "<chave-secreta>",
    "Issuer": "ProjetoMigracao.Api",
    "Audience": "ProjetoMigracao.Client",
    "ExpiresMinutes": 180
  },
  "ConnectionStrings": {
    "DefaultConnection": "<connection-string-sqlserver>"
  }
}
```

### Frontend - environment.ts

```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7xxx/api'
};
```

### Proxy de desenvolvimento - proxy.conf.json

```json
{
  "/api": {
    "target": "https://localhost:7xxx",
    "secure": false
  }
}
```

---

## Inicializacao do Banco

O metodo InitializeDatabase() e chamado no startup do backend e executa:
1. Aplica migrations pendentes automaticamente
2. Executa seed de dados iniciais se necessario

```csharp
app.Services.InitializeDatabase();
```
