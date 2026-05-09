# Documentacao do Sistema Moderno

> Migracao de WebForms (ASP.NET) para Clean Architecture (ASP.NET Core + Angular 18)

---

## Indice de Documentos

| Arquivo | Responsabilidade |
|---------|-----------------|
| [01-historia.md](./01-historia.md) | Historia, objetivo e jornada de cada perfil de usuario |
| [02-arquitetura.md](./02-arquitetura.md) | Arquitetura, camadas, tecnologias e padroes de projeto |
| [03-autenticacao.md](./03-autenticacao.md) | JWT, perfis de acesso, multi-tenant e isolamento de dados |
| [04-pesquisa.md](./04-pesquisa.md) | Modulo de pesquisa: tipos de step, regras e fluxo de execucao |
| [05-sorteio.md](./05-sorteio.md) | Modulo de sorteio: cadastro, execucao e coleta de participantes |
| [06-api.md](./06-api.md) | Referencia completa de todos os endpoints da API |
| [07-frontend.md](./07-frontend.md) | Estrutura Angular, rotas, guards e componentes |
| [08-modelo-dados.md](./08-modelo-dados.md) | Entidades, relacionamentos e indices do banco de dados |
| [09-agente-mestre.md](./09-agente-mestre.md) | Agente orquestrador: responsabilidades e fluxo de tarefas |
| [10-agente-testes.md](./10-agente-testes.md) | Agente de testes: estrategia, cobertura e casos de teste |

---

## Visao Geral do Sistema

Plataforma de avaliacao de satisfacao e desempenho operada via QR Code.
Empresas cadastram filiais, configuram pesquisas com sequencias livres de steps e
disponibilizam QR Codes para que clientes finais avaliem o atendimento sem login, sem app.

Stack:
- Backend: ASP.NET Core 8 + Entity Framework Core + SQL Server
- Frontend: Angular 18 + PrimeNG + TypeScript + Angular Signals

Perfis de acesso: ADMINISTRADOR | MATRIZ | FILIAL | Participante (anonimo)
