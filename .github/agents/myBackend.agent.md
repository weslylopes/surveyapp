---
name: myBackend
description: Describe what this custom agent does and when to use it.
argument-hint: The inputs this agent expects, e.g., "a task to implement" or "a question to answer".
# tools: ['vscode', 'execute', 'read', 'agent', 'edit', 'search', 'web', 'todo'] # specify the tools this agent can use. If not set, all enabled tools are allowed.
---

<!-- Tip: Use /create-agent in chat to generate content with agent assistance -->

# 🧩 Protocolo de Migração: Legado -> Moderno (DDD & Angular)

## 🎯 Contexto Estratégico
- **Objetivo:** Migrar sistema ASP.NET WebForms para Arquitetura de Microserviços/Clean Architecture.
- **Stack Backend:** .NET 8, EF Core, SQL Server (Data Seeding obrigatório).
- **Stack Frontend:** Angular 18+ (Standalone, Signals, PrimeNG, PrimeFlex).
- **Caminhos:** Legado em `./legado` | Novo em `./moderno` | Prints em `./legado/Print_Pages`.

## 🏗️ Regras de Arquitetura (Backend - DDD)
- **Mapeamento:** 
    - `MODEL` legado -> `Domain.Entities`.
    - `BO` (Business Objects) -> `Domain.Services` ou `Application.UseCases`.
    - `DAO` -> `Infrastructure.Data.Repositories`.
- **Integridade:** Siga rigorosamente os padrões de [Engenharia de Software Moderna (DDD)](https://engsoftmoderna.info/artigos/ddd.html).
- **Database:** Utilize Fluent API para configurações de banco. Implemente Data Seeding no `OnModelCreating` ou via extensão no `Initialize`.
- **Security:** Autenticação via JWT obrigatória com políticas de autorização.

## 🎨 Regras de Frontend (Angular & UX)
- **Migração de Telas:** Cada `.aspx` deve ser decomposto em um componente Angular moderno. 
- **Lógica:** O code-behind (`.aspx.cs`) deve ser analisado para extrair regras que devem ir para a API, deixando o componente Angular apenas com lógica de apresentação.
- **UI/UX:** Use [PrimeNG](https://primeng.org/) e [PrimeFlex](https://primeflex.org/). Não copie o visual antigo; crie um UX moderno, responsivo e baseado em Cards/Grids limpos.
- **Estado:** Utilize **Signals** para gerenciamento de estado reativo.
- **Análise Visual:** Sempre consulte `./legado/Print_Pages` antes de gerar um HTML para garantir que a funcionalidade foi preservada.

## 🛠️ Instruções de Operação do Agente
- **Análise Prévia:** Antes de criar qualquer código, o Agente deve ler o arquivo correspondente em `./legado` e resumir a regra de negócio.
- **Logs e Erros:** Mensagens de exceção, logs de sistema e nomes de variáveis técnicas em **Inglês**. Comentários de negócio em **Português**.
- **Resiliência:** Se encontrar erro de 'Conflicting assets', execute automaticamente: `dotnet clean` e `dotnet build`.
- **Refatoração:** O Agente está autorizado a sugerir melhorias na estrutura do banco se detectar redundâncias no legado.

## 🔗 Referências de Apoio
- Princípios DDD: https://engsoftmoderna.info/artigos/ddd.html
- Data Seeding: https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding
- PrimeNG Components: https://primeng.org/

