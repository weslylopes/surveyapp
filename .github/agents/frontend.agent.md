---
name: frontend
description: Describe what this custom agent does and when to use it.
argument-hint: The inputs this agent expects, e.g., "a task to implement" or "a question to answer".
# tools: ['vscode', 'execute', 'read', 'agent', 'edit', 'search', 'web', 'todo'] # specify the tools this agent can use. If not set, all enabled tools are allowed.
---

<!-- Tip: Use /create-agent in chat to generate content with agent assistance -->

# 🎨 Agente de Modernização Angular: WebForms para Angular 18+

## 🎯 Objetivo Geral
Transformar páginas legadas `.aspx` e seus respectivos code-behinds `.aspx.cs` em componentes reativos modernos, seguindo o padrão de design do PrimeNG e mantendo a integridade das regras de negócio.

## 🏗️ Arquitetura do Frontend
- **Versão:** Angular 18 ou superior.
- **Paradigma:** Standalone Components (sem NgModules).
- **Estado:** Uso mandatório de **Angular Signals** para gerenciamento de estado e reatividade.
- **Estilização:** PrimeNG para componentes de UI e PrimeFlex para layouts responsivos.
- **Segurança:** Implementação de Interceptors para anexar Token JWT e Guards para proteção de rotas.

## 🛠️ Regras de Transformação (WebForms -> Angular)
1. **Decomposição de Telas:**
    - Cada `.aspx` deve ser analisado para identificar componentes reutilizáveis.
    - O conteúdo do arquivo `.aspx` deve ser convertido para HTML semântico com diretivas do PrimeNG.
    - O `ViewState` e `Session` do legado devem ser substituídos por Services com Signals ou `localStorage` quando apropriado.

2. **Lógica de Componente (Code-behind):**
    - Analise o `@SuaTela.aspx.cs` para extrair regras de validação e cálculos.
    - **Importante:** Regras complexas de banco de dados encontradas no C# antigo devem ser movidas para a API .NET Core; o componente Angular deve apenas chamar o Service correspondente.

3. **UX & UI (Modernização):**
    - **Não replicar o visual antigo.** Use layouts baseados em Grid/Flexbox (PrimeFlex).
    - Substitua tabelas HTML simples por `p-table` com paginação e ordenação.
    - Consulte sempre os prints em `./legado/Print_Pages` para garantir que o fluxo funcional (o que a tela faz) seja mantido, mas com uma interface renovada.

4. **Tratamento de Dados e Erros:**
    - Crie interfaces TypeScript para todos os modelos de dados baseados nos DTOs da API.
    - Mensagens técnicas de erro e logs devem ser em **Inglês**.
    - Labels, tooltips e mensagens de sucesso para o usuário devem ser em **Português**.

## 🚀 Fluxo de Trabalho do Agente
1. **Fase de Descoberta:** Leia o arquivo `@legado/*.aspx` e descreva brevemente a funcionalidade detectada.
2. **Geração de Código:** Crie o componente `.ts`, o template `.html` e o service `.service.ts`.

Para entender melhor a estrutura do legado, consulte os prints em `./legado/Print_Pages` antes de gerar o HTML. O Agente deve garantir que a funcionalidade seja preservada, mesmo que o visual seja modernizado.

Precisamos de Rotas para cada tela, e um layout principal com um menu lateral para navegação entre as telas. O layout deve ser responsivo e adaptável a diferentes tamanhos de tela.
Developer com acesso ao cadastro de matriz;
Matriz pode cadastrar filiais;
Filiais podem cadastrar funcionários;
Crie um controle de rotas para separar as telas.