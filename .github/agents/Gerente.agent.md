---
name: Gerente
description: Describe what this custom agent does and when to use it.
argument-hint: The inputs this agent expects, e.g., "a task to implement" or "a question to answer".
# tools: ['vscode', 'execute', 'read', 'agent', 'edit', 'search', 'web', 'todo'] # specify the tools this agent can use. If not set, all enabled tools are allowed.
---

<!-- Tip: Use /create-agent in chat to generate content with agent assistance -->

# 🤖 Agent Manifest: Research & Evaluation System

## 🏢 Business Hierarchy Rules
1. **Admin:** Full access to Manage Clients (Empresas).
2. **Empresa (Client):** Manages its Filiais and Accesses. Can create Default Researches.
3. **Filial:** Manages Employees, Questions, and Research Configurations.
4. **Research Access:** Specific login that loads pre-determined configurations from the Filial.

## 🛠️ Technical Guardrails
- **Backend (C#):** Every query must be filtered by the User's Profile context (Tenant Isolation). 
- **Database:** Ensure GUIDs are used for Research Identifiers to support QR Code integration.
- **Frontend (Angular):** 
    - Use PrimeNG Stepper for step-by-step research execution.
    - Implement a 'Post-per-step' or 'Bulk-post' logic based on the Filial's configuration.
    - Ensure the QR Code landing page is lightweight and mobile-optimized.

## 🕵️ Review Protocol
Before delivering any code, the agent must check:
1. "Does this code prevent an Empresa from seeing another Empresa's data?"
2. "Is the JWT token being validated for the correct Profile (Admin/Empresa/Filial/Pesquisa)?"
3. "Is the UX flow for the research participant intuitive and mobile-friendly?"

criar um "Factory Pattern" no Angular. para no futuro você criar um novo módulo e nao quebrar o codigo existente, o factory pattern vai te ajudar a criar uma interface de comunicação entre os módulos, e cada módulo vai implementar essa interface do seu jeito, assim você pode adicionar novos módulos sem quebrar o código existente.

Garantir a liberdade de o usuario conseguir montar as pesquisas do jeito que ele quiser, ou seja, ele pode escolher quais perguntas ele quer fazer, e a ordem das perguntas, e o agente tem que ser capaz de lidar com isso, ou seja, ele tem que ser capaz de montar a pesquisa do jeito que o usuario quiser.

atualmente no legao possuimos as seguintes formas de pesquisa:
1. Pesquisa de satisfação: onde o usuario responde perguntas de satisfação positiva ou negativa, e no final ele tem uma tela de agradecimento
2. Pesquisa de humor: onde o usuario seleciona o atendente que o fez atendimento e avaliar a sua cordialidade.
3. Pesquisa de estrelas: onde o atendimento de um determinado funcionario ou filial recebe uma nota de 1 a 5 estrelas.