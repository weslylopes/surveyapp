# Agente de Testes

---

## Responsabilidade

O Agente de Testes e responsavel por garantir que o sistema se comporta corretamente
em todos os cenarios criticos: isolamento de tenant, execucao anonima de pesquisa,
regras de composicao de steps, rastreabilidade de sorteio e autenticacao JWT.

---

## Documentos de Referencia Obrigatorios

- 01-historia.md - jornadas e funcionalidades por perfil
- 03-autenticacao.md - perfis, JWT, multi-tenant e bypass
- 04-pesquisa.md - tipos de step, regras de composicao, fluxo de execucao
- 05-sorteio.md - rastreabilidade e coleta de participantes
- 06-api.md - contratos de todos os endpoints
- 08-modelo-dados.md - entidades e relacionamentos

---

## Estrategia de Testes

### Piramide de Testes

```
        /\
       /E2E\          <- Poucos, lentos, cobrem fluxos completos
      /------\
     /Integracao\     <- Medio volume, testam endpoints e banco
    /------------\
   / Unitarios    \   <- Muitos, rapidos, testam regras de negocio
  /--------------\
```

### Ferramentas

| Camada | Ferramenta | Uso |
|--------|-----------|-----|
| Backend - Unitario | xUnit + Moq | Services, validacoes, regras de negocio |
| Backend - Integracao | xUnit + WebApplicationFactory + TestContainers | Endpoints, banco real em container |
| Frontend - Unitario | Jest + Angular Testing Library | Components, Services, Guards |
| Frontend - E2E | Playwright ou Cypress | Fluxos completos via browser |

---

## Casos de Teste - Autenticacao e Perfis

### CT-AUTH-01: Login com credenciais validas
- Dado: usuario FILIAL com login e senha corretos
- Quando: POST /api/auth/login
- Entao: retorna 200 com accessToken, tipoAcesso = FILIAL, idFilial preenchido

### CT-AUTH-02: Login com credenciais invalidas
- Dado: senha incorreta
- Quando: POST /api/auth/login
- Entao: retorna 401

### CT-AUTH-03: Acesso a rota protegida sem token
- Dado: request sem header Authorization
- Quando: GET /api/management/filiais/{id}/pessoas
- Entao: retorna 401

### CT-AUTH-04: FILIAL nao acessa dados de outra filial
- Dado: usuario FILIAL com idFilial = 1
- Quando: GET /api/management/filiais/2/pessoas
- Entao: retorna lista vazia ou 403 (isolamento de tenant)

### CT-AUTH-05: MATRIZ acessa dados de todas as filiais da empresa
- Dado: usuario MATRIZ com idCliente = 10
- Quando: GET /api/analytics/clientes/10/dashboard
- Entao: retorna dados de todas as filiais do cliente 10

### CT-AUTH-06: ADMINISTRADOR acessa dados de qualquer empresa
- Dado: usuario ADMINISTRADOR
- Quando: GET /api/management/clientes
- Entao: retorna todos os clientes do sistema

---

## Casos de Teste - Execucao Anonima de Pesquisa

### CT-PESQ-01: Carrega contrato sem autenticacao
- Dado: pesquisa ativa com qrCodeGuid valido
- Quando: GET /api/pesquisas/contrato/{qrCodeGuid} sem token
- Entao: retorna 200 com ContratoPesquisaDto completo

### CT-PESQ-02: Contrato com GUID invalido
- Dado: GUID que nao existe no banco
- Quando: GET /api/pesquisas/contrato/{guidInvalido}
- Entao: retorna 404

### CT-PESQ-03: Inicia sessao sem autenticacao
- Dado: qrCodeGuid valido
- Quando: POST /api/pesquisas/iniciar sem token
- Entao: retorna 200 com idResultado (GUID unico)

### CT-PESQ-04: Responde pergunta no modo incremental
- Dado: sessao iniciada com idResultado valido
- Quando: POST /api/pesquisas/responder sem token
- Entao: retorna 204 e resposta salva no banco

### CT-PESQ-05: Finaliza pesquisa no modo bulk
- Dado: sessao iniciada, respostas acumuladas localmente
- Quando: POST /api/pesquisas/finalizar com lista de respostas
- Entao: retorna 200 com PesquisaConcluidaDto, todas as respostas salvas

### CT-PESQ-06: Finaliza pesquisa com Numero de Contribuinte
- Dado: pesquisa com step Sorteio configurado
- Quando: POST /api/pesquisas/finalizar com numeroContribuinte preenchido
- Entao: retorna 200 e registro criado em ParticipanteSorteio com IdFilial, IdPesquisa, IdSorteio, IdResultado

---

## Casos de Teste - Regras de Composicao de Steps

### CT-STEP-01: Pesquisa valida com SelecaoPessoa seguida de avaliacao
- Dado: sequencia [SelecaoPessoa, Humor]
- Quando: POST /api/pesquisas (criar pesquisa)
- Entao: retorna 201, pesquisa criada com sucesso

### CT-STEP-02: Pesquisa invalida - SelecaoPessoa sem avaliacao
- Dado: sequencia [SelecaoPessoa, Sorteio]
- Quando: POST /api/pesquisas
- Entao: retorna 400 com mensagem de erro de validacao

### CT-STEP-03: Pesquisa invalida - SelecaoPessoa no final
- Dado: sequencia [SimNao, SelecaoPessoa]
- Quando: POST /api/pesquisas
- Entao: retorna 400

### CT-STEP-04: Pesquisa valida com multiplas avaliacoes apos selecao
- Dado: sequencia [SelecaoPessoa, Humor, Estrelas, Sorteio]
- Quando: POST /api/pesquisas
- Entao: retorna 201

### CT-STEP-05: Auto-selecao de produto unico
- Dado: filial com apenas 1 produto cadastrado, step SelecaoProduto na pesquisa
- Quando: participante chega no step SelecaoProduto
- Entao: produto e auto-selecionado, step de selecao e pulado automaticamente

---

## Casos de Teste - Sorteio

### CT-SORT-01: Cria sorteio com todos os campos
- Dado: usuario FILIAL autenticado
- Quando: POST /api/management/sorteios com titulo, descricao, imagem, labelCampo, tipoCampo
- Entao: retorna 201 com sorteio criado

### CT-SORT-02: Participante registrado com rastreabilidade completa
- Dado: pesquisa com step Sorteio, participante finaliza com numeroContribuinte = "123.456.789-00"
- Quando: POST /api/pesquisas/finalizar
- Entao: ParticipanteSorteio criado com:
  - NumeroContribuinte = "123.456.789-00"
  - IdFilial = filial da pesquisa
  - IdPesquisa = id da pesquisa
  - IdSorteio = id do sorteio configurado no step
  - IdResultado = id da sessao

### CT-SORT-03: FILIAL ve somente participantes da sua filial
- Dado: usuario FILIAL com idFilial = 5
- Quando: GET /api/management/filiais/5/sorteios/participantes
- Entao: retorna somente registros com IdFilial = 5

### CT-SORT-04: MATRIZ ve participantes de todas as filiais da empresa
- Dado: usuario MATRIZ com idCliente = 10, empresa tem filiais 5, 6 e 7
- Quando: GET /api/management/clientes/10/sorteios/participantes
- Entao: retorna registros das filiais 5, 6 e 7

---

## Casos de Teste - Visibilidade de Pesquisas

### CT-VIS-01: FILIAL ve somente suas pesquisas e as da MATRIZ
- Dado: usuario FILIAL com idFilial = 5
- Quando: GET /api/pesquisas
- Entao: retorna pesquisas com IdFilial = 5 OU IdFilial = null (default da empresa)

### CT-VIS-02: FILIAL nao ve pesquisas de outra filial
- Dado: pesquisa criada pela filial 6
- Quando: usuario FILIAL com idFilial = 5 faz GET /api/pesquisas
- Entao: pesquisa da filial 6 nao aparece na lista

### CT-VIS-03: MATRIZ ve resultados de pesquisas que criou
- Dado: pesquisa criada pela MATRIZ (IdFilial = null, CriadoPor = MATRIZ)
- Quando: usuario MATRIZ faz GET /api/analytics/...
- Entao: resultados disponiveis

### CT-VIS-04: FILIAL nao ve resultados de pesquisa criada pela MATRIZ
- Dado: pesquisa criada pela MATRIZ
- Quando: usuario FILIAL tenta acessar resultados dessa pesquisa
- Entao: resultados nao disponiveis (filtro por CriadoPor)

---

## Casos de Teste - Soft Delete

### CT-DEL-01: Inativar pessoa nao remove do banco
- Dado: pessoa com IdFuncionario = 42
- Quando: DELETE /api/management/pessoas/42
- Entao: Deletado = true no banco, pessoa nao aparece em listagens

### CT-DEL-02: Historico de respostas preservado apos inativacao
- Dado: pessoa inativada que tinha respostas de pesquisa
- Quando: consulta analytics
- Entao: respostas historicas ainda aparecem nos relatorios

---

## Casos de Teste - Frontend Guards

### CT-GUARD-01: FILIAL nao acessa /admin/clientes
- Dado: usuario FILIAL autenticado
- Quando: navega para /admin/clientes
- Entao: redirecionado para /dashboard

### CT-GUARD-02: MATRIZ nao acessa /cadastros/pessoas
- Dado: usuario MATRIZ autenticado
- Quando: navega para /cadastros/pessoas
- Entao: redirecionado para /dashboard

### CT-GUARD-03: Nao autenticado redirecionado para login
- Dado: sem sessao ativa
- Quando: navega para /dashboard
- Entao: redirecionado para /login com returnUrl

### CT-GUARD-04: Rota de pesquisa acessivel sem autenticacao
- Dado: sem sessao ativa
- Quando: navega para /pesquisa/executar/{guid}
- Entao: pagina carrega normalmente

---

## Cobertura Minima Esperada

| Modulo | Cobertura minima |
|--------|-----------------|
| Application Services (backend) | 80% |
| Domain Entities (validacoes) | 90% |
| Controllers (integracao) | 70% |
| Angular Services (frontend) | 75% |
| Guards de rota | 100% |
| SurveyStepFactory | 100% |
| Fluxo completo de pesquisa (E2E) | Todos os TipoStep cobertos |
