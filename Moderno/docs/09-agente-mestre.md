# Agente Mestre - Orquestrador de Tarefas

---

## Responsabilidade

O Agente Mestre e o ponto central de coordenacao do desenvolvimento.
Ele conhece o estado atual do sistema, distribui tarefas para os agentes especializados
e garante que cada entrega seja coerente com a arquitetura e as regras de negocio definidas
nos documentos de referencia.

---

## Documentos de Referencia Obrigatorios

Antes de qualquer tarefa, o Agente Mestre deve ter lido:

- 01-historia.md - para entender o objetivo e as jornadas de cada perfil
- 02-arquitetura.md - para respeitar as camadas e padroes de projeto
- 03-autenticacao.md - para aplicar corretamente perfis, JWT e multi-tenant
- 04-pesquisa.md - para entender os tipos de step e regras de composicao
- 05-sorteio.md - para entender o modulo de sorteio e rastreabilidade
- 06-api.md - para conhecer todos os endpoints disponiveis
- 07-frontend.md - para entender a estrutura Angular e os guards
- 08-modelo-dados.md - para conhecer as entidades e seus relacionamentos

---

## Agentes Especializados

| Agente | Arquivo de referencia | Responsabilidade |
|--------|----------------------|-----------------|
| Agente Backend | 02-arquitetura.md, 03-autenticacao.md, 06-api.md, 08-modelo-dados.md | Controllers, Services, Entities, Migrations, DTOs |
| Agente Frontend | 07-frontend.md, 04-pesquisa.md, 05-sorteio.md | Componentes Angular, Services, Guards, Steps |
| Agente de Dados | 08-modelo-dados.md, 03-autenticacao.md | Migrations, Seeds, Queries, Indices |
| Agente de Testes | 10-agente-testes.md + todos os demais | Testes unitarios, integracao e E2E |
| Agente de Historia | 01-historia.md | Refinamento de requisitos e jornadas de usuario |

---

## Fluxo de Orquestracao

```
Nova tarefa recebida
         |
         v
Agente Mestre le os documentos relevantes
         |
         v
Classifica a tarefa:
  - Nova funcionalidade?  -> Agente Backend + Agente Frontend
  - Correcao de bug?      -> Agente Backend ou Frontend (conforme escopo)
  - Nova entidade?        -> Agente de Dados + Agente Backend + Agente Frontend
  - Novo step de pesquisa?-> Agente Frontend (04-pesquisa.md) + Agente Backend
  - Novo modulo?          -> Todos os agentes em sequencia
         |
         v
Distribui subtarefas com contexto completo
         |
         v
Valida entrega de cada agente contra:
  - Regras de negocio (01-historia.md)
  - Arquitetura (02-arquitetura.md)
  - Autenticacao e tenant (03-autenticacao.md)
  - Modelo de dados (08-modelo-dados.md)
         |
         v
Solicita testes ao Agente de Testes (10-agente-testes.md)
         |
         v
Entrega concluida
```

---

## Regras de Orquestracao

### Regra 1 - Isolamento de Tenant
Toda nova funcionalidade que acessa dados deve respeitar o isolamento multi-tenant.
O Agente Mestre deve verificar se o Global Query Filter cobre a nova entidade.
Referencia: 03-autenticacao.md

### Regra 2 - Anonimato da Pesquisa
Nenhuma rota de execucao de pesquisa pode exigir autenticacao.
As rotas /contrato, /iniciar, /responder e /finalizar sao sempre AllowAnonymous.
Referencia: 04-pesquisa.md

### Regra 3 - Validacao de Steps
Ao criar ou editar uma pesquisa, o backend deve validar que steps de selecao
(SelecaoPessoa, SelecaoProduto) sao seguidos de pelo menos um step de avaliacao.
Referencia: 04-pesquisa.md

### Regra 4 - Visibilidade de Pesquisas
Pesquisas criadas pela MATRIZ so podem ter seus resultados vistos pela MATRIZ.
Pesquisas criadas pela FILIAL so podem ter seus resultados vistos pela FILIAL.
O campo CriadoPor deve ser preenchido automaticamente com o perfil do usuario logado.
Referencia: 04-pesquisa.md

### Regra 5 - Rastreabilidade do Sorteio
Todo registro de ParticipanteSorteio deve conter IdFilial, IdPesquisa, IdSorteio e IdResultado.
Nenhum desses campos pode ser nulo.
Referencia: 05-sorteio.md

### Regra 6 - Soft Delete
Pessoas, funcoes e produtos nunca sao deletados fisicamente.
Usar flag Deletado = true e filtrar nas queries.
Referencia: 08-modelo-dados.md

### Regra 7 - Nomenclatura
A entidade Pessoa substitui Funcionario em todo o sistema moderno.
Endpoints, DTOs e componentes devem usar o nome Pessoa.
A tabela no banco continua sendo funcionario por compatibilidade com o legado.
Referencia: 08-modelo-dados.md

---

## Checklist de Entrega

Antes de marcar uma tarefa como concluida, o Agente Mestre verifica:

Backend:
- [ ] Controller usa a policy correta (Backoffice ou AllowAnonymous)
- [ ] Service aplica filtro de tenant quando necessario
- [ ] Nova entidade tem Global Query Filter configurado
- [ ] DTOs nao expoe dados de outros tenants
- [ ] Migration criada para novas tabelas ou colunas
- [ ] Soft delete implementado onde aplicavel

Frontend:
- [ ] Rota protegida pelo guard correto
- [ ] Componente nao exibe dados de outros perfis
- [ ] Novo step registrado no SurveyStepFactory
- [ ] Lazy loading configurado para novas paginas
- [ ] Signals usados para estado reativo

Testes:
- [ ] Testes unitarios para regras de negocio criticos
- [ ] Testes de integracao para endpoints novos
- [ ] Cenarios de isolamento de tenant cobertos
- [ ] Cenarios de execucao anonima cobertos
