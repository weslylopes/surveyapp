# Modelo de Dados

---

## Resumo das Alteracoes

| Alteracao | Descricao |
|-----------|-----------|
| PKs padronizadas | Todas as tabelas usam coluna `Id` como PK (sem prefixo) |
| Nova tabela TipoStep | Catalogo de tipos de step, referenciado por FK em PesquisaOrdem e Pergunta |
| Nova tabela Tipo | Substitui Funcao, serve para classificar Pessoa e Produto |
| Pesquisa com vigencia | Colunas DataInicio e DataFim controlam quando a pesquisa e exibida |

---

## Diagrama de Entidades

```
+----------+       +----------+       +--------------+   +--------------+
| Cliente  | 1---N |  Filial  | 1---N |    Pessoa    |   |   Produto    |
| (Empresa)|       |          |       | IdTipo (FK)  |   | IdTipo (FK)  |
+----------+       +----+-----+       +--------------+   +--------------+
                        |                    |                  |
                        |             +------+------+----------+
                        |             |
                        |          +--+------+
                        |          |  Tipo   |  <- substitui Funcao
                        |          | (Pessoa |
                        |          |  e Prod)|
                        |          +---------+
                        |
              +---------+-----------+------------------+
              |         |           |                  |
         +----+---+ +---+----+ +----+----+  +----------+---+
         |TipoStep| |Pergunta| |  Ordem  |  |   Sorteio    |
         +----+---+ +---+----+ +---------+  +----------+---+
              |         |                              |
              |    +----+                              |
              |    |                                   |
         +----+----+----------+    +-------------------+------+
         |     Pesquisa       |    |    PesquisaOrdem          |
         | (template)         |    | IdTipoStep (FK)           |
         | DataInicio         |    | IdPergunta?               |
         | DataFim            |    | IdSorteio?                |
         | QrCodeGuid         |    | RequereAvaliacao          |
         | CriadoPor          |    +---------------------------+
         +--------+-----------+
                  |
     +------------+------------------+
     |                               |
+----+--------------------+   +------+------------------+
| ConfiguracaoPesquisa    |   |   ResultadoPesquisa     |
| Filial                  |   | (sessao de execucao)    |
| SalvamentoIncremental   |   | Id (GUID)               |
| TimeoutMinutos          |   | Status                  |
+-------------------------+   | DataInicio, DataFim     |
                              +------+------------------+
                                     |
                   +-----------------+------------------+
                   |                                    |
         +---------+------------------+   +-------------+-------------+
         |    RespostaPesquisa        |   |   ParticipanteSorteio     |
         | Valor, Nota                |   | NumeroContribuinte        |
         | IdPessoa (nullable)        |   | IdFilial                  |
         | IdProduto (nullable)       |   | IdPesquisa                |
         +----------------------------+   | IdSorteio                 |
                                         | IdResultado               |
                                         | DataParticipacao          |
                                         +---------------------------+
```

---

## Entidades Legadas

### Cliente (Empresa)

```
Cliente
+-- Id           (int, PK)           <- era IdCliente
+-- Nome         (nvarchar)
+-- ...dados da empresa
```

### Filial

```
Filial
+-- Id           (int, PK)           <- era IdFilial
+-- IdCliente    (int, FK -> Cliente)
+-- Nome         (nvarchar)
+-- ...dados da filial
```

### Tipo (substitui Funcao)

Tabela unificada que classifica tanto Pessoa quanto Produto.
O campo Contexto indica para qual entidade o tipo se aplica.

```
Tipo
+-- Id           (int, PK)           <- era IdFuncao
+-- IdFilial     (int, FK -> Filial)
+-- IdCliente    (int, FK -> Cliente)
+-- Nome         (nvarchar 100)
+-- Contexto     (nvarchar 20)       - 'Pessoa' | 'Produto' | 'Ambos'
+-- Ativo        (bit)
```

Exemplos de registros:
- Nome = "Atendente", Contexto = "Pessoa"
- Nome = "Gerente",   Contexto = "Pessoa"
- Nome = "Eletronico", Contexto = "Produto"
- Nome = "Servico",   Contexto = "Ambos"

### Pessoa (tabela: funcionario)

```
Pessoa
+-- Id           (int, PK)           <- era IdFuncionario
+-- IdCliente    (int, FK -> Cliente)
+-- IdFilial     (int, FK -> Filial)
+-- IdTipo       (int?, FK -> Tipo)  <- era coluna Funcao (nvarchar), agora FK
+-- Nome         (nvarchar 255)
+-- Sobrenome    (nvarchar 255)
+-- Profissao    (nvarchar 100)
+-- HoraEntrada  (nvarchar 10)
+-- HoraSaida    (nvarchar 10)
+-- Foto         (nvarchar 255)
+-- ImgText      (nvarchar max)
+-- Status       (nvarchar 20)
+-- Deletado     (bit)
```

### Pergunta

```
Pergunta
+-- Id           (int, PK)           <- era IdPergunta
+-- IdFilial     (int, FK -> Filial)
+-- IdTipoStep   (int, FK -> TipoStep) <- era coluna TipoAvalia (nvarchar)
+-- HtmlPergunta (nvarchar max)
+-- Descricao    (nvarchar max)
```

### Ordem (legado)

```
Ordem
+-- Id           (int, PK)           <- era IdOrdem
+-- IdFilial     (int, FK -> Filial)
+-- IdPergunta   (int, FK -> Pergunta)
+-- Definicao    (nvarchar 255)
+-- Sequencia    (int)
+-- TipoAvalia   (nvarchar 30)       <- mantido por compatibilidade com legado
+-- Objeto       (nvarchar 50)
```

---

## Entidade Produto

```
Produto
+-- Id           (int, PK)           <- era IdProduto
+-- IdFilial     (int, FK -> Filial)
+-- IdCliente    (int, FK -> Cliente)
+-- IdTipo       (int?, FK -> Tipo)  <- novo: classifica o produto
+-- Nome         (nvarchar 255)
+-- Descricao    (nvarchar, nullable)
+-- Imagem       (nvarchar, nullable)
+-- Ativo        (bit)
+-- Deletado     (bit)
```

---

## Tabela de Catalogo: TipoStep

Tabela de catalogo que define os tipos de step disponiveis no sistema.
Permite adicionar novos tipos sem alterar codigo, apenas inserindo registros.

```
TipoStep
+-- Id               (int, PK)
+-- Codigo           (nvarchar 50, UNIQUE)  - chave de negocio usada no codigo
+-- Label            (nvarchar 100)         - nome exibido ao usuario
+-- Descricao        (nvarchar 500)         - descricao para o assistente de configuracao
+-- Icone            (nvarchar 50)          - nome do icone PrimeNG
+-- RequereAvaliacao (bit)                  - true = deve ser seguido de avaliacao
+-- RequereConfig    (bit)                  - true = precisa de configuracao adicional (pergunta/sorteio)
+-- Ativo            (bit)
+-- Ordem            (int)                  - ordem de exibicao no catalogo do wizard
```

Registros iniciais (seed):

| Id | Codigo | Label | RequereAvaliacao | RequereConfig | Ordem |
|----|--------|-------|:----------------:|:-------------:|:-----:|
| 1 | SelecaoPessoa | Selecionar Pessoa | 1 | 0 | 1 |
| 2 | SelecaoProduto | Selecionar Produto | 1 | 0 | 2 |
| 3 | SimNao | Pergunta Sim/Nao | 0 | 1 | 3 |
| 4 | Humor | Avaliacao de Humor | 0 | 1 | 4 |
| 5 | Estrelas | Avaliacao por Estrelas | 0 | 1 | 5 |
| 6 | Indicacao | Campo de Indicacao | 0 | 0 | 6 |
| 7 | Sorteio | Sorteio/Promocao | 0 | 1 | 7 |

---

## Entidades de Pesquisa

### Pesquisa (template)

```
Pesquisa
+-- Id           (uniqueidentifier, PK)  <- era coluna "Id" - sem alteracao de nome
+-- IdCliente    (int, FK -> Cliente)
+-- IdFilial     (int?, FK -> Filial)    - null = pesquisa default da empresa
+-- Nome         (nvarchar 255)
+-- Descricao    (nvarchar 1000, nullable)
+-- TipoPesquisa (nvarchar 50)           - 'Satisfacao' | 'Humor' | 'Estrelas'
+-- QrCodeGuid   (uniqueidentifier, UNIQUE) - imutavel apos criacao
+-- CriadoPor    (nvarchar)              - 'MATRIZ' | 'FILIAL'
+-- Ativa        (bit)
+-- DataCriacao  (datetime2)
+-- DataInicio   (datetime2, nullable)   <- NOVO: data a partir da qual a pesquisa e exibida
+-- DataFim      (datetime2, nullable)   <- NOVO: data ate a qual a pesquisa e exibida
```

Regra de vigencia:
- Se DataInicio e nula: pesquisa disponivel imediatamente apos criacao
- Se DataFim e nula: pesquisa nao tem data de encerramento
- A pesquisa so e exibida no QR Code se: DataInicio <= hoje <= DataFim (quando ambas preenchidas)
- Pesquisa inativa (Ativa = false) nunca e exibida, independente das datas

### PesquisaOrdem (step da pesquisa)

```
PesquisaOrdem
+-- Id               (int, PK)
+-- IdPesquisa       (uniqueidentifier, FK -> Pesquisa)
+-- IdTipoStep       (int, FK -> TipoStep)  <- era coluna TipoStep (nvarchar)
+-- Sequencia        (int)                  - UNIQUE por pesquisa
+-- IdPergunta       (int?, FK -> Pergunta) - preenchido quando TipoStep requer config de pergunta
+-- IdSorteio        (int?, FK -> Sorteio)  - preenchido quando TipoStep = Sorteio
+-- Objeto           (nvarchar 50, nullable)
```

Nota: RequereAvaliacao foi removido desta tabela.
Agora e lido diretamente de TipoStep.RequereAvaliacao via JOIN.

### ConfiguracaoPesquisaFilial

```
ConfiguracaoPesquisaFilial
+-- Id                    (int, PK)
+-- IdFilial              (int, FK -> Filial)    - UNIQUE por pesquisa
+-- IdPesquisa            (uniqueidentifier, FK -> Pesquisa)
+-- SalvamentoIncremental (bit)
+-- TimeoutMinutos        (int, nullable)
+-- Ativa                 (bit)
```

### ResultadoPesquisa (sessao de execucao)

```
ResultadoPesquisa
+-- Id           (uniqueidentifier, PK)  <- era IdResultado
+-- IdPesquisa   (uniqueidentifier, FK -> Pesquisa)
+-- IdFilial     (int, FK -> Filial)
+-- IdCliente    (int, FK -> Cliente)
+-- Status       (nvarchar)              - 'EmAndamento' | 'Concluido' | 'Abandonado'
+-- DataInicio   (datetime2)
+-- DataFim      (datetime2, nullable)
```

### RespostaPesquisa

```
RespostaPesquisa
+-- Id               (bigint, PK)
+-- IdResultado      (uniqueidentifier, FK -> ResultadoPesquisa)  <- referencia Id de ResultadoPesquisa
+-- IdPesquisaOrdem  (int, FK -> PesquisaOrdem)
+-- IdPergunta       (int, FK -> Pergunta)
+-- Valor            (nvarchar, nullable)
+-- Nota             (int, nullable)
+-- IdPessoa         (int?, FK -> Pessoa, nullable)
+-- IdProduto        (int?, FK -> Produto, nullable)
```

---

## Entidades de Sorteio

### Sorteio

```
Sorteio
+-- Id           (int, PK)
+-- IdFilial     (int, FK -> Filial)
+-- IdCliente    (int, FK -> Cliente)
+-- Titulo       (nvarchar 255)
+-- Descricao    (nvarchar 1000)
+-- Imagem       (nvarchar)              - URL ou base64
+-- LabelCampo   (nvarchar)              - ex: "CPF", "Numero do Cupom"
+-- TipoCampo    (nvarchar)              - 'texto' | 'numero'
+-- Ativo        (bit)
+-- DataCriacao  (datetime2)
```

### ParticipanteSorteio

```
ParticipanteSorteio
+-- Id                  (int, PK)
+-- IdSorteio           (int, FK -> Sorteio)
+-- IdPesquisa          (uniqueidentifier, FK -> Pesquisa)
+-- IdFilial            (int, FK -> Filial)
+-- IdResultado         (uniqueidentifier, FK -> ResultadoPesquisa)  <- referencia Id de ResultadoPesquisa
+-- NumeroContribuinte  (nvarchar)
+-- DataParticipacao    (datetime2)
```

---

## Mapeamento de Renomeacoes de PK

Tabela de referencia para migrations e ajustes de codigo:

| Tabela | PK antiga | PK nova |
|--------|-----------|---------|
| cliente | IdCliente | Id |
| filial | IdFilial | Id |
| funcionario (Pessoa) | IdFuncionario | Id |
| funcao (Tipo) | IdFuncao | Id |
| pergunta | IdPergunta | Id |
| ordem | IdOrdem | Id |
| produto | IdProduto | Id |
| sorteio | Id | Id (sem alteracao) |
| participante_sorteio | Id | Id (sem alteracao) |
| pesquisa | Id | Id (sem alteracao) |
| pesquisa_ordem | Id | Id (sem alteracao) |
| configuracao_pesquisa_filial | Id | Id (sem alteracao) |
| resultado_pesquisa | IdResultado | Id |
| resposta_pesquisa | Id | Id (sem alteracao) |

---

## Indices Importantes

| Tabela | Indice | Motivo |
|--------|--------|--------|
| tipo_step | codigo UNIQUE | Lookup por codigo de negocio |
| pesquisa | qr_code_guid UNIQUE | Lookup rapido pelo QR Code |
| pesquisa | (id_cliente, id_filial) | Filtro de tenant |
| pesquisa | (data_inicio, data_fim) | Filtro de vigencia |
| pesquisa | ativa | Filtro de pesquisas ativas |
| pesquisa_ordem | (id_pesquisa, sequencia) UNIQUE | Garante sequencia unica por pesquisa |
| pesquisa_ordem | id_tipo_step | Lookup por tipo de step |
| configuracao_pesquisa_filial | (id_filial, id_pesquisa) UNIQUE | Uma config por filial por pesquisa |
| resultado_pesquisa | id_pesquisa | Performance em alto volume |
| resultado_pesquisa | (id_filial, data_inicio) | Filtros de analytics |
| resultado_pesquisa | status | Filtro por status |
| resposta_pesquisa | id_resultado | Lookup por sessao |
| resposta_pesquisa | id_pergunta | Analytics por pergunta |
| resposta_pesquisa | (id_resultado, id_pergunta) UNIQUE | Evita duplicatas |
| tipo | (id_filial, contexto) | Filtro de tipos por contexto |

---

## Impacto nas Outras Camadas

### Backend - alteracoes necessarias

1. Renomear propriedades de PK nas entidades C# (IdCliente -> Id, IdFuncionario -> Id, etc.)
2. Criar entidade TipoStep com seed no DbInitializer
3. Renomear entidade Funcao para Tipo, adicionar campo Contexto
4. Adicionar FK IdTipo em Pessoa e Produto
5. Alterar FK IdTipoStep em PesquisaOrdem (era string TipoStep)
6. Alterar FK IdTipoStep em Pergunta (era string TipoAvalia)
7. Adicionar colunas DataInicio e DataFim em Pesquisa
8. Criar migration para todas as alteracoes
9. Atualizar Global Query Filters para usar novo nome de PK onde necessario
10. Atualizar DTOs e Services para refletir as mudancas

### Frontend - alteracoes necessarias

1. Atualizar interfaces TypeScript para usar Id em vez de IdCliente, IdFuncionario, etc.
2. Substituir referencias a Funcao por Tipo nos services e componentes
3. Adicionar campo Contexto no cadastro de Tipo
4. Adicionar filtro por Contexto nos dropdowns (ex: dropdown de tipo de pessoa so mostra Contexto = Pessoa)
5. Adicionar campos DataInicio e DataFim no wizard de criacao de pesquisa (Etapa 1)
6. Exibir badge de vigencia na listagem de pesquisas (Ativa / Agendada / Encerrada)

### Regra de vigencia no backend

Ao carregar o contrato da pesquisa via QR Code:

```csharp
// PesquisaApplicationService.CarregarContratoPorQrCodeAsync
var hoje = DateTime.UtcNow;
var pesquisa = await context.Pesquisas
    .Where(p => p.QrCodeGuid == qrCodeGuid
             && p.Ativa
             && (p.DataInicio == null || p.DataInicio <= hoje)
             && (p.DataFim == null || p.DataFim >= hoje))
    .FirstOrDefaultAsync(ct);

if (pesquisa == null)
    throw new KeyNotFoundException("Pesquisa nao encontrada ou fora do periodo de vigencia.");
```
