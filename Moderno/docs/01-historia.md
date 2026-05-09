# Historia da Aplicacao

---

## Objetivo

O sistema e uma plataforma de avaliacao de satisfacao e desempenho operada via QR Code
em pontos de atendimento. Empresas cadastram suas filiais, configuram pesquisas personalizadas
com sequencias livres de steps e disponibilizam QR Codes para que clientes finais avaliem o
atendimento sem login, sem app, sem friccao.

Os gestores acompanham resultados em tempo real por dashboards analiticos, identificando
tendencias de humor, satisfacao e indicacao por pessoa, por produto, por filial e por periodo.
O sistema tambem suporta coleta de dados para sorteios diretamente dentro do fluxo da pesquisa.

---

## Contexto de Migracao

O sistema foi originalmente construido em ASP.NET WebForms com acesso direto ao banco de dados.
A migracao moderniza a arquitetura para:

- Backend: Clean Architecture com ASP.NET Core 8 e Entity Framework Core
- Frontend: SPA Angular 18 com PrimeNG, substituindo as paginas ASPX
- Autenticacao: JWT stateless, substituindo Session/Forms Authentication
- Banco: SQL Server com isolamento multi-tenant via Global Query Filters
- Pesquisa: Novo modulo nativo com steps flexiveis e execucao 100% anonima via QR Code

---

## Perfis de Usuario

| Perfil | Quem e | Acesso |
|--------|--------|--------|
| ADMINISTRADOR | Administrador global da plataforma | Tudo, sem restricao de tenant |
| MATRIZ | Gestor corporativo de uma empresa | Dados de todas as filiais da empresa |
| FILIAL | Operador de uma unidade especifica | Dados somente da sua filial |
| Participante | Qualquer pessoa com o QR Code | Execucao anonima de pesquisa |

Nao existe perfil AVALIACAO. Toda execucao de pesquisa e completamente anonima.
Qualquer pessoa com acesso a URL do QR Code pode responder sem nenhuma autenticacao.

---

## Jornada do ADMINISTRADOR

O ADMINISTRADOR e o responsavel tecnico e operacional da plataforma.
Enxerga e gerencia todos os dados sem restricao de tenant.

Acoes:

1. Cadastra clientes (empresas)
   - Acessa /admin/clientes
   - Cria o registro da empresa com nome e dados de contato
   - Endpoint: POST /api/management/clientes

2. Cria filiais para os clientes
   - Cadastra as unidades fisicas de cada empresa
   - Define configuracoes de mobile por filial (timeout, modo de salvamento)
   - Endpoints: POST /api/management/filiais, PUT /api/management/filiais/{id}/mobile-config

3. Suporte e diagnostico
   - Acessa qualquer rota do backoffice de qualquer filial
   - Visualiza dashboard de qualquer empresa
   - Ve participantes de sorteio de qualquer filial

4. Apos login e redirecionado para /admin/clientes

---

## Jornada da MATRIZ

O perfil MATRIZ representa o gestor corporativo de uma empresa.
Enxerga dados de todas as filiais da sua empresa, mas nao acessa dados de outras empresas.

Acoes:

1. Gerencia as filiais da empresa
   - Acessa /empresa/filiais
   - Cria e atualiza filiais
   - Endpoints: GET/POST/PUT /api/management/filiais

2. Cria pesquisas padrao da empresa (heranca)
   - Cria pesquisas com IdFilial = null, que se tornam pesquisas default da empresa
   - Todas as filiais sem pesquisa propria herdam automaticamente
   - Resultados dessas pesquisas sao visiveis somente pela MATRIZ
   - Endpoint: POST /api/pesquisas

3. Cria sorteios da empresa
   - Cadastra sorteios que podem ser usados por qualquer filial
   - Acessa /sorteios
   - Endpoint: POST /api/management/sorteios

4. Acompanha dashboard consolidado
   - Visualiza metricas de todas as filiais: humor, estrelas, indicacoes por mes
   - Endpoint: GET /api/analytics/clientes/{idCliente}/dashboard

5. Ve participantes de sorteio de todas as filiais
   - Acessa /sorteios/participantes
   - Endpoint: GET /api/management/clientes/{id}/sorteios/participantes

6. Apos login e redirecionado para /empresa/filiais

---

## Jornada da FILIAL

O perfil FILIAL e o gestor operacional de uma unidade especifica.
So enxerga dados da sua propria filial (isolamento automatico via Global Query Filter).

Acoes:

1. Cadastra e gerencia pessoas
   - Acessa /cadastros/pessoas
   - Cadastra os colaboradores que serao avaliados nas pesquisas
   - Pode buscar por nome, filtrar por turno ou listar todos
   - Inativa pessoas desligadas (soft delete, historico preservado)
   - Endpoints: GET/POST/PUT/DELETE /api/management/filiais/{id}/pessoas

2. Cadastra funcoes (cargos)
   - Acessa /cadastros/funcoes
   - Define os cargos da filial (ex.: Atendente, Caixa, Gerente)
   - Endpoints: GET/POST/PUT/DELETE /api/management/filiais/{id}/funcoes

3. Cadastra perguntas
   - Acessa /cadastros/perguntas
   - Cria o banco de perguntas disponiveis para compor pesquisas
   - Endpoints: GET/POST/PUT/DELETE /api/management/filiais/{id}/perguntas

4. Cadastra produtos
   - Acessa /cadastros/produtos
   - Cadastra os produtos que poderao ser avaliados nas pesquisas
   - Endpoints: GET/POST/PUT/DELETE /api/management/filiais/{id}/produtos

5. Cria e configura pesquisas
   - Acessa /pesquisas
   - Cria templates com sequencia livre de steps (qualquer combinacao de TipoStep)
   - Valida que steps de selecao sao seguidos de avaliacao complementar
   - Configura modo de execucao: incremental (resposta a resposta) ou bulk (tudo no final)
   - Define timeout de sessao
   - Cada pesquisa gera um QrCodeGuid unico e imutavel para o QR Code fisico
   - Endpoints: POST /api/pesquisas, PUT /api/pesquisas/{id}/ordens, POST /api/pesquisas/configuracao-filial

6. Cadastra sorteios
   - Acessa /sorteios
   - Define titulo, descricao, imagem, label e tipo do campo de coleta
   - Endpoint: POST /api/management/sorteios

7. Ve participantes de sorteio da sua filial
   - Acessa /sorteios/participantes
   - Visualiza Numeros de Contribuinte coletados, com data e pesquisa de origem
   - Endpoint: GET /api/management/filiais/{id}/sorteios/participantes

8. Acompanha analytics da filial
   - Acessa /dashboard e /relatorios
   - Visualiza humor por pessoa, estrelas mensais, indicacoes por periodo

9. Apos login e redirecionado para /cadastros/pessoas

---

## Jornada do Participante (QR Code - Anonimo)

Nao e um perfil autenticado. E qualquer pessoa que escaneia o QR Code.
Nao precisa de login, credencial ou app.

Acoes:

1. Escaneia o QR Code
   - URL: https://sistema.com/pesquisa/executar/{qrCodeGuid}
   - O GUID e unico por pesquisa e imutavel

2. Carrega o contrato da pesquisa
   - GET /api/pesquisas/contrato/{qrCodeGuid} sem autenticacao
   - Recebe todos os steps com seus tipos e configuracoes

3. Inicia a sessao
   - POST /api/pesquisas/iniciar sem autenticacao
   - Recebe idResultado (GUID unico desta sessao)

4. Percorre os steps na ordem definida pelo criador
   - Cada step e renderizado pelo SurveyStepFactory conforme o TipoStep
   - Ao selecionar uma pessoa ou produto, os steps de avaliacao seguintes ficam vinculados
   - No step de Sorteio, digita seu Numero de Contribuinte no campo configurado

5. Finaliza a pesquisa
   - POST /api/pesquisas/finalizar sem autenticacao
   - Respostas e participacao no sorteio sao persistidas com rastreabilidade completa
   - Recebe mensagem de agradecimento

---

## Resumo de Funcionalidades por Perfil

| Funcionalidade | ADMINISTRADOR | MATRIZ | FILIAL | Participante |
|----------------|:-------------:|:------:|:------:|:------------:|
| Cadastrar clientes (empresas) | X | - | - | - |
| Cadastrar filiais | X | X | - | - |
| Configurar mobile da filial | X | - | - | - |
| Cadastrar pessoas | X | - | X | - |
| Cadastrar funcoes (cargos) | X | - | X | - |
| Cadastrar perguntas | X | - | X | - |
| Cadastrar produtos | X | - | X | - |
| Criar pesquisas (template) | X | X | X | - |
| Configurar pesquisa por filial | X | - | X | - |
| Criar pesquisa padrao da empresa | X | X | - | - |
| Cadastrar sorteios | X | X | X | - |
| Ver participantes sorteio (filial) | X | - | X | - |
| Ver participantes sorteio (empresa) | X | X | - | - |
| Executar pesquisa via QR Code | - | - | - | X |
| Participar de sorteio via QR Code | - | - | - | X |
| Dashboard da filial (analytics) | X | - | X | - |
| Dashboard da empresa (consolidado) | X | X | - | - |
| Ver humor por pessoa | X | - | X | - |
| Ver estrelas mensais | X | - | X | - |
| Ver indicacoes por pessoa | X | - | X | - |

---

## Ciclo de Vida de uma Pesquisa

```
ADMINISTRADOR/MATRIZ      FILIAL                  PARTICIPANTE
--------------------      ------                  ------------
1. Cria empresa      3. Cadastra pessoas     8. Escaneia QR Code
2. Cria filial       4. Cadastra produtos    9. Carrega contrato
                     5. Cria perguntas      10. Inicia sessao
                     6. Cria pesquisa       11. Percorre steps
                        (steps livres)      12. Finaliza pesquisa
                     7. Configura filial
                        (incremental/bulk,
                         timeout)
                        [QR Code gerado]
                              |
                        [Resultado salvo]
                              |
              ----------------+----------------
              |                               |
         FILIAL ve                      MATRIZ ve
         analytics da filial            dashboard consolidado
         + participantes sorteio        + participantes de
           da filial                      todas as filiais
```

---

## Visibilidade de Pesquisas por Criador

| Criador | Quem pode usar | Quem ve os resultados |
|---------|----------------|-----------------------|
| MATRIZ | Todas as filiais da empresa | Somente a MATRIZ (e ADMINISTRADOR) |
| FILIAL | Somente a filial criadora | Somente a FILIAL criadora (e ADMINISTRADOR) |

Implementado via campo CriadoPor na entidade Pesquisa e filtros na camada de aplicacao.

Heranca de pesquisa padrao:

```
MATRIZ cria pesquisa (IdFilial = null)
         |
         v
  Pesquisa Default da Empresa
  (uso: todas as filiais | resultados: somente MATRIZ)
         |
    +----+----+
    |         |
 Filial A  Filial B   <- sem pesquisa propria -> herdam a default
    |
 Filial C  <- tem pesquisa propria -> usa a sua
```
