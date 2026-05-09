# Plano de Execucao - Fases e Agentes

Estado atual do codigo vs documentacao (maio 2026).

---

## Estado Atual do Codigo

### Backend - O que existe
- Entidades: Cliente, Filial, Funcionario, Funcao, Pergunta, Ordem, Pesquisa,
  PesquisaOrdem, ConfiguracaoPesquisaFilial, ResultadoPesquisa, RespostaPesquisa,
  MLogin, Principal, Produto, Promocao
- Controllers: Auth, Management, Pesquisa, Analytics, Survey (legado)
- Services: IAuthApplicationService, IManagementApplicationService,
  IPesquisaApplicationService, IAnalyticsApplicationService, ISurveyApplicationService
- Migrations: InitialCreate, AddSurveyTables, ExpandFuncionarioImgTextToMax, SeedTestSurvey

### Backend - O que FALTA
- Entidade TipoStep (catalogo de tipos de step)
- Entidade Tipo (substitui Funcao, serve para Pessoa e Produto)
- Entidade Sorteio
- Entidade ParticipanteSorteio
- Colunas DataInicio e DataFim em Pesquisa
- Campo CriadoPor em Pesquisa
- Campo IdTipoStep em PesquisaOrdem (hoje e string TipoAvalia)
- Campo IdTipo em Funcionario (hoje e string Funcao)
- Campo IdTipo em Produto
- Endpoint GET /api/pesquisas/wizard/contexto
- Renomeacao de PKs (IdFuncionario -> Id, IdFuncao -> Id, IdPergunta -> Id, etc.)

### Frontend - O que existe
- Pages: login, dashboard, clientes, filiais, funcionarios, funcoes, ordens,
  perguntas, pesquisas, pesquisa-execucao
- Steps de execucao: estrelas-step, humor-step, sim-nao-step
- SurveyStepFactory (interface e registry, sem implementacao completa)

### Frontend - O que FALTA
- Pages: produtos, sorteios, sorteios-participantes, pessoas (renomear funcionarios)
- Steps de execucao: selecao-pessoa, selecao-produto, indicacao, sorteio
- Wizard de criacao de pesquisa (pesquisa-wizard com 5 etapas)
- Campos DataInicio/DataFim no formulario de pesquisa
- Badge de vigencia na listagem de pesquisas
- Dropdown de Tipo com filtro por Contexto (Pessoa/Produto)

---

## Fases de Execucao

---

### FASE 1 - Reestruturacao do Banco de Dados
Agente: Agente de Dados (referencia: 08-modelo-dados.md)

Esta fase deve ser executada primeiro pois todas as outras dependem do banco correto.

Passos:

1.1 - Criar entidade TipoStep e seed inicial
- Criar Domain/Entities/TipoStep.cs com os campos: Id, Codigo, Label, Descricao,
  Icone, RequereAvaliacao, RequereConfig, Ativo, Ordem
- Registrar no AppDbContext
- Adicionar seed no DbInitializer com os 7 tipos:
  SelecaoPessoa, SelecaoProduto, SimNao, Humor, Estrelas, Indicacao, Sorteio

1.2 - Renomear Funcao para Tipo e adicionar campo Contexto
- Renomear Domain/Entities/Funcao.cs para Tipo.cs
- Alterar PK de IdFuncao para Id
- Alterar coluna de "idfuncao" para "id"
- Adicionar campo Contexto (nvarchar 20): 'Pessoa' | 'Produto' | 'Ambos'
- Atualizar AppDbContext (DbSet<Funcao> -> DbSet<Tipo>)
- Atualizar Global Query Filter

1.3 - Atualizar entidade Funcionario (Pessoa)
- Alterar PK de IdFuncionario para Id, coluna de "idfuncionario" para "id"
- Substituir campo string Funcao por IdTipo (int?, FK -> Tipo)
- Adicionar navigation property Tipo

1.4 - Atualizar entidade Pergunta
- Alterar PK de IdPergunta para Id, coluna de "idpergunta" para "id"
- Substituir campo string TipoAvalia por IdTipoStep (int, FK -> TipoStep)
- Adicionar navigation property TipoStep

1.5 - Atualizar entidade PesquisaOrdem
- Substituir campo string TipoAvalia por IdTipoStep (int, FK -> TipoStep)
- Remover campo RequereAvaliacao (agora lido de TipoStep via JOIN)
- Adicionar navigation property TipoStep

1.6 - Atualizar entidade Pesquisa
- Alterar coluna PK para garantir nome "id" (ja esta correto)
- Adicionar campo CriadoPor (nvarchar 10): 'MATRIZ' | 'FILIAL'
- Adicionar campo DataInicio (datetime2, nullable)
- Adicionar campo DataFim (datetime2, nullable)

1.7 - Atualizar entidade Produto
- Alterar PK de IdProduto para Id, coluna de "idproduto" para "id"
- Adicionar campo IdTipo (int?, FK -> Tipo)
- Adicionar navigation property Tipo

1.8 - Criar entidade Sorteio
- Criar Domain/Entities/Sorteio.cs
- Campos: Id, IdFilial, IdCliente, Titulo, Descricao, Imagem, LabelCampo, TipoCampo, Ativo, DataCriacao
- Registrar no AppDbContext com Global Query Filter por IdFilial/IdCliente

1.9 - Criar entidade ParticipanteSorteio
- Criar Domain/Entities/ParticipanteSorteio.cs
- Campos: Id, IdSorteio, IdPesquisa, IdFilial, IdResultado, NumeroContribuinte, DataParticipacao
- Registrar no AppDbContext com Global Query Filter por IdFilial

1.10 - Atualizar entidade RespostaPesquisa
- Renomear IdFuncionario para IdPessoa (coluna: id_pessoa)
- Adicionar campo IdProduto (int?, FK -> Produto)

1.11 - Criar migration consolidada
- Gerar migration "ReestruturaModeloCompleto" cobrindo todas as alteracoes acima
- Verificar que indices documentados em 08-modelo-dados.md estao criados

Prompt sugerido para o agente:
"Leia o arquivo docs/08-modelo-dados.md completo. Execute as alteracoes de banco
descritas na secao 'Impacto nas Outras Camadas - Backend'. Crie as entidades TipoStep,
Tipo (renomeando Funcao), Sorteio e ParticipanteSorteio. Atualize Funcionario, Pergunta,
PesquisaOrdem, Pesquisa, Produto e RespostaPesquisa conforme o mapeamento de renomeacoes
de PK e novos campos. Registre tudo no AppDbContext, atualize os Global Query Filters
e gere uma migration consolidada."

---

### FASE 2 - Atualizacao dos Services e DTOs do Backend
Agente: Agente Backend (referencia: 06-api.md, 08-modelo-dados.md)

Depende da Fase 1 concluida.

Passos:

2.1 - Atualizar DTOs de Pessoa (ex-Funcionario)
- Renomear FuncionarioDto para PessoaDto
- Substituir campo string Funcao por IdTipo (int?) e NomeTipo (string?)
- Atualizar FuncionarioUpsertDto -> PessoaUpsertDto com IdTipo

2.2 - Atualizar DTOs de Funcao -> Tipo
- Renomear FuncaoDto para TipoDto
- Adicionar campo Contexto
- Renomear FuncaoUpsertDto -> TipoUpsertDto

2.3 - Criar DTOs de Sorteio
- SorteioDto, SorteioUpsertDto
- ParticipanteSorteioDto (com campos de rastreabilidade)

2.4 - Atualizar DTOs de Pesquisa
- Adicionar CriadoPor, DataInicio, DataFim em PesquisaDto e CriarPesquisaDto

2.5 - Atualizar DTOs de PesquisaOrdem
- Substituir TipoAvalia por IdTipoStep e CodigoTipoStep
- Adicionar RequereAvaliacao (lido de TipoStep)

2.6 - Criar DTO WizardContextoDto
- Campos: Perguntas[], Pessoas[], Produtos[], Sorteios[], TipoSteps[]

2.7 - Atualizar IManagementApplicationService
- Renomear metodos de Funcionario para Pessoa
- Renomear metodos de Funcao para Tipo
- Adicionar metodos de Sorteio: UpsertSorteioAsync, ListarSorteiosAsync, RemoverSorteioAsync
- Adicionar metodos de participantes: ListarParticipantesSorteioFilialAsync, ListarParticipantesSorteioClienteAsync

2.8 - Atualizar ManagementApplicationService (implementacao)
- Implementar todos os novos metodos
- Garantir que CriadoPor e preenchido automaticamente com o perfil do usuario logado

2.9 - Atualizar IPesquisaApplicationService
- Adicionar ObterContextoWizardAsync
- Atualizar CarregarContratoPorQrCodeAsync para validar vigencia (DataInicio/DataFim)

2.10 - Atualizar PesquisaApplicationService (implementacao)
- Implementar ObterContextoWizardAsync
- Adicionar filtro de vigencia no carregamento do contrato

Prompt sugerido para o agente:
"Leia os arquivos docs/06-api.md e docs/08-modelo-dados.md. A Fase 1 de banco ja foi
concluida. Atualize todos os DTOs em Application/DTOs para refletir as mudancas:
renomear Funcionario->Pessoa, Funcao->Tipo, adicionar Sorteio e ParticipanteSorteio,
adicionar CriadoPor/DataInicio/DataFim em Pesquisa, substituir TipoAvalia por IdTipoStep
em PesquisaOrdem. Atualize as interfaces e implementacoes dos services. Crie o endpoint
GET /api/pesquisas/wizard/contexto. Garanta que o filtro de vigencia de pesquisa
(DataInicio/DataFim) e aplicado ao carregar o contrato via QR Code."

---

### FASE 3 - Atualizacao dos Controllers do Backend
Agente: Agente Backend (referencia: 06-api.md, 03-autenticacao.md)

Depende da Fase 2 concluida.

Passos:

3.1 - Atualizar ManagementController
- Renomear todos os endpoints de /funcionarios para /pessoas
- Renomear todos os endpoints de /funcoes para /tipos
- Adicionar endpoints de Sorteio: GET/POST/PUT/DELETE /sorteios
- Adicionar endpoints de participantes:
  GET /filiais/{id}/sorteios/participantes
  GET /clientes/{id}/sorteios/participantes

3.2 - Atualizar PesquisaController
- Adicionar GET /api/pesquisas/wizard/contexto
- Garantir que CriadoPor e preenchido automaticamente no POST /api/pesquisas

3.3 - Atualizar SurveyController (legado)
- Renomear endpoint /funcionarios/selecao para /pessoas/selecao

3.4 - Atualizar AnalyticsController
- Renomear parametros e rotas de funcionarios para pessoas onde aplicavel

Prompt sugerido para o agente:
"Leia o arquivo docs/06-api.md. A Fase 2 ja foi concluida. Atualize os controllers:
renomeie endpoints de /funcionarios para /pessoas e /funcoes para /tipos no
ManagementController. Adicione os endpoints de Sorteio e participantes conforme
documentado. Adicione GET /api/pesquisas/wizard/contexto no PesquisaController.
Garanta que o campo CriadoPor e preenchido automaticamente com o perfil do JWT."

---

### FASE 4 - Atualizacao do Frontend: Renomeacoes e Novos Cadastros
Agente: Agente Frontend (referencia: 07-frontend.md, 01-historia.md)

Depende da Fase 3 concluida.

Passos:

4.1 - Atualizar interfaces TypeScript
- Renomear FuncionarioDto -> PessoaDto em todos os models
- Renomear FuncaoDto -> TipoDto, adicionar campo Contexto
- Adicionar SorteioDto, ParticipanteSorteioDto
- Atualizar PesquisaDto com CriadoPor, DataInicio, DataFim
- Atualizar PesquisaOrdemDto: substituir tipoAvalia por idTipoStep e codigoTipoStep

4.2 - Renomear page funcionarios para pessoas
- Renomear pasta pages/funcionarios para pages/pessoas
- Atualizar componente, service e rota (/cadastros/funcionarios -> /cadastros/pessoas)
- Atualizar dropdown de Tipo com filtro por Contexto = 'Pessoa'

4.3 - Renomear page funcoes para tipos
- Renomear pasta pages/funcoes para pages/tipos
- Atualizar componente, service e rota (/cadastros/funcoes -> /cadastros/tipos)
- Adicionar campo Contexto no formulario (select: Pessoa | Produto | Ambos)

4.4 - Criar page produtos
- Criar pages/produtos com CRUD completo
- Rota: /cadastros/produtos (guard: filialGuard)
- Dropdown de Tipo com filtro por Contexto = 'Produto'
- Campos: Nome, Descricao, Imagem, IdTipo, Ativo

4.5 - Criar page sorteios
- Criar pages/sorteios com CRUD completo
- Rota: /sorteios (guard: filialGuard)
- Campos: Titulo, Descricao, Imagem (upload/URL), LabelCampo, TipoCampo, Ativo

4.6 - Criar page sorteios-participantes
- Criar pages/sorteios-participantes com listagem somente leitura
- Rota: /sorteios/participantes (guard: filialGuard para FILIAL, empresaGuard para MATRIZ)
- Colunas: NumeroContribuinte, DataParticipacao, Filial, Pesquisa, Sorteio
- Filtros: por sorteio, por periodo, por filial (MATRIZ)

4.7 - Atualizar rotas em app.routes.ts
- Adicionar /cadastros/pessoas, /cadastros/tipos, /cadastros/produtos
- Adicionar /sorteios, /sorteios/participantes
- Remover /cadastros/funcionarios e /cadastros/funcoes (ou manter como redirect)

4.8 - Atualizar sidebar/menu de navegacao
- Refletir as novas rotas e nomes

Prompt sugerido para o agente:
"Leia os arquivos docs/07-frontend.md e docs/01-historia.md. A Fase 3 do backend ja
foi concluida. Execute as seguintes tarefas no frontend Angular:
1) Atualize todas as interfaces TypeScript para refletir as mudancas de modelo
2) Renomeie a page funcionarios para pessoas e funcoes para tipos
3) Crie as pages produtos, sorteios e sorteios-participantes com CRUD completo
4) Atualize as rotas e o menu de navegacao
Siga os guards documentados: filialGuard para operacoes de filial, empresaGuard
para sorteios-participantes da MATRIZ."

---

### FASE 5 - Novos Steps de Execucao de Pesquisa
Agente: Agente Frontend (referencia: 04-pesquisa.md, 07-frontend.md)

Depende da Fase 4 concluida.

Passos:

5.1 - Criar step SelecaoPessoa
- Criar pages/pesquisa-execucao/steps/selecao-pessoa-step/
- Exibe lista de pessoas da filial para selecao
- Se apenas 1 pessoa: auto-seleciona e avanca automaticamente
- Emite idPessoa na resposta local

5.2 - Criar step SelecaoProduto
- Criar pages/pesquisa-execucao/steps/selecao-produto-step/
- Exibe lista de produtos da filial para selecao
- Se apenas 1 produto: auto-seleciona e avanca automaticamente
- Emite idProduto na resposta local

5.3 - Criar step Indicacao
- Criar pages/pesquisa-execucao/steps/indicacao-step/
- Campo de texto livre
- Emite valor (string) na resposta local

5.4 - Criar step Sorteio
- Criar pages/pesquisa-execucao/steps/sorteio-step/
- Exibe titulo, descricao e imagem do sorteio
- Campo com label configuravel (ex: "CPF")
- Tipo do campo: texto ou numero (conforme TipoCampo do sorteio)
- Emite numeroContribuinte na resposta local

5.5 - Registrar novos steps no SurveyStepFactory
- Atualizar survey-step.factory.ts com os 4 novos tipos
- Garantir que o switch/registry cobre todos os 7 TipoStep

5.6 - Atualizar PesquisaExecucaoPage
- Atualizar para usar IdTipoStep/CodigoTipoStep em vez de TipoAvalia
- Garantir que idPessoa e idProduto sao passados nas respostas
- Garantir que numeroContribuinte e enviado no finalizar

Prompt sugerido para o agente:
"Leia o arquivo docs/04-pesquisa.md completo. A Fase 4 ja foi concluida. Crie os
4 novos steps de execucao de pesquisa: SelecaoPessoa, SelecaoProduto, Indicacao e
Sorteio. Cada step deve implementar a interface ISurveyStep. Registre todos no
SurveyStepFactory. Atualize PesquisaExecucaoPage para usar CodigoTipoStep em vez
de TipoAvalia, e para incluir idPessoa, idProduto e numeroContribuinte nas respostas."

---

### FASE 6 - Wizard de Criacao de Pesquisa (Assistente de Configuracao)
Agente: Agente Frontend + Agente Backend (referencia: 11-agente-assistente-pesquisa.md)

Depende das Fases 4 e 5 concluidas.

Passos:

6.1 - Backend: endpoint de contexto do wizard
- Verificar se GET /api/pesquisas/wizard/contexto foi criado na Fase 3
- Se nao: criar agora conforme especificado em 11-agente-assistente-pesquisa.md

6.2 - Frontend: estrutura base do wizard
- Criar pages/pesquisas/pesquisa-wizard/ com a estrutura de diretorios documentada
- Criar WizardState model e PesquisaWizardService com logica de validacao
- Criar componente PesquisaWizardComponent com stepper PrimeNG (p-steps)

6.3 - Frontend: Etapa 1 - Identidade da Pesquisa
- Campos: Nome, Descricao, TipoPesquisa, DataInicio (opcional), DataFim (opcional)
- Exibir aviso de visibilidade diferente para FILIAL e MATRIZ
- Validacao: nome obrigatorio, tipo obrigatorio

6.4 - Frontend: Etapa 2 - Montagem dos Steps
- Catalogo de steps (painel esquerdo) com os 7 tipos
- Sequencia atual (painel direito) reordenavel com CDK DragDrop
- Painel lateral de configuracao ao adicionar step
- Validacao em tempo real com alertas vermelho/amarelo/verde
- Botao "Avancar" bloqueado enquanto houver erros vermelhos

6.5 - Frontend: Etapa 3 - Revisao da Sequencia
- Simulador mobile (320px) com preview real dos steps
- Informacoes: total de steps, tempo estimado, tem sorteio

6.6 - Frontend: Etapa 4 - Configuracao de Execucao
- Modo de salvamento (incremental/bulk) com descricao de quando usar cada um
- Timeout de sessao com validacao (1-60 minutos ou sem timeout)
- Aviso sobre geracao do QR Code

6.7 - Frontend: Etapa 5 - Confirmacao e Criacao
- Resumo completo da pesquisa
- Botoes de edicao rapida por etapa
- Chamadas a API em sequencia: sorteios inline -> pesquisa -> configuracao
- Tela de sucesso com QR Code para download

6.8 - Frontend: Atualizar pagina /pesquisas
- Substituir botao "Nova Pesquisa" por link para /pesquisas/nova
- Adicionar coluna de vigencia (badge: Ativa/Agendada/Encerrada)
- Adicionar botao de download do QR Code na listagem

Prompt sugerido para o agente:
"Leia o arquivo docs/11-agente-assistente-pesquisa.md completo. As Fases 1 a 5 ja
foram concluidas. Implemente o Assistente de Configuracao de Pesquisa (wizard com
5 etapas) conforme especificado. Use p-steps do PrimeNG para o stepper. Use CDK
DragDrop para reordenacao de steps na Etapa 2. Implemente a validacao em tempo real
de composicao de steps. Na Etapa 5, execute as chamadas a API em sequencia:
sorteios inline primeiro, depois POST /api/pesquisas, depois POST /api/pesquisas/configuracao-filial.
Exiba o QR Code na tela de sucesso."

---

### FASE 7 - Testes
Agente: Agente de Testes (referencia: 10-agente-testes.md)

Depende de todas as fases anteriores concluidas.

Passos:

7.1 - Testes unitarios de backend
- Testar validacao de vigencia de pesquisa (DataInicio/DataFim)
- Testar preenchimento automatico de CriadoPor
- Testar isolamento de tenant para Sorteio e ParticipanteSorteio
- Testar que TipoStep.RequereAvaliacao e lido corretamente

7.2 - Testes de integracao de backend
- Cobrir todos os novos endpoints de Sorteio e participantes
- Cobrir endpoint de contexto do wizard
- Cobrir fluxo completo de pesquisa com step Sorteio (incluindo ParticipanteSorteio)
- Cobrir filtro de vigencia no carregamento do contrato via QR Code

7.3 - Testes de frontend
- Testar guards de rota para novas paginas (produtos, sorteios, participantes)
- Testar SurveyStepFactory com todos os 7 tipos
- Testar validacao do wizard (CT-WIZ-01 a CT-WIZ-10 do arquivo 10-agente-testes.md)
- Testar auto-selecao de pessoa/produto unico

7.4 - Testes E2E
- Fluxo completo: criar pesquisa via wizard -> gerar QR Code -> executar pesquisa -> ver participante no sorteio
- Fluxo de vigencia: pesquisa fora do periodo nao e exibida

Prompt sugerido para o agente:
"Leia o arquivo docs/10-agente-testes.md completo. Todas as fases de implementacao
foram concluidas. Execute os casos de teste documentados, priorizando:
1) Isolamento de tenant para Sorteio e ParticipanteSorteio
2) Validacao de vigencia de pesquisa
3) Todos os CT-WIZ do wizard
4) Fluxo completo E2E com step Sorteio"

---

## Resumo das Fases

| Fase | Descricao | Agente | Depende de |
|------|-----------|--------|------------|
| 1 | Reestruturacao do banco de dados | Agente de Dados | - |
| 2 | Services e DTOs do backend | Agente Backend | Fase 1 |
| 3 | Controllers do backend | Agente Backend | Fase 2 |
| 4 | Frontend: renomeacoes e novos cadastros | Agente Frontend | Fase 3 |
| 5 | Frontend: novos steps de execucao | Agente Frontend | Fase 4 |
| 6 | Wizard de criacao de pesquisa | Frontend + Backend | Fases 4 e 5 |
| 7 | Testes | Agente de Testes | Todas |

---

## Notas Importantes

### Compatibilidade com legado
A tabela `funcionario` no banco mantem o nome original por compatibilidade.
A entidade C# e renomeada para Pessoa mas o atributo [Table("funcionario")] permanece.
O mesmo vale para `funcao` -> entidade Tipo mas tabela `funcao` no banco.

### Ordem das migrations
As migrations devem ser criadas na seguinte ordem para evitar conflitos de FK:
1. TipoStep (sem dependencias)
2. Tipo (sem dependencias externas novas)
3. Sorteio (depende de Filial e Cliente)
4. Alteracoes em Funcionario (adiciona IdTipo)
5. Alteracoes em Produto (adiciona IdTipo)
6. Alteracoes em Pergunta (adiciona IdTipoStep)
7. Alteracoes em PesquisaOrdem (adiciona IdTipoStep, remove TipoAvalia)
8. Alteracoes em Pesquisa (adiciona CriadoPor, DataInicio, DataFim)
9. ParticipanteSorteio (depende de Sorteio, Pesquisa, Filial, ResultadoPesquisa)
10. Alteracoes em RespostaPesquisa (renomeia IdFuncionario, adiciona IdProduto)

### Renomeacao de PKs - estrategia
As PKs antigas (IdFuncionario, IdFuncao, etc.) existem no banco legado com dados.
A migration deve usar RenameColumn para preservar os dados existentes.
Nao usar DROP + ADD pois perderia os dados.
