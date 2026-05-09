# Modulo de Sorteio

---

## Visao Geral

O modulo de Sorteio permite configurar um step especial dentro da pesquisa para coletar
dados de participantes de promocoes. O participante digita seu Numero de Contribuinte
(CPF, numero de cupom, telefone, etc.) durante o fluxo da pesquisa.

Todos os dados coletados sao salvos em uma tabela especifica com rastreabilidade completa:
qual filial, qual pesquisa, qual sorteio e qual sessao originou o registro.

---

## Entidade Sorteio

```
Sorteio
+-- Id              (int, PK)
+-- IdFilial        (int, FK -> Filial)
+-- IdCliente       (int, FK -> Cliente)
+-- Titulo          (nvarchar 255)   ex: "Concorra a um vale-presente"
+-- Descricao       (nvarchar 1000)  ex: "Preencha seu CPF e participe"
+-- Imagem          (nvarchar)       URL ou base64 do banner
+-- LabelCampo      (nvarchar)       ex: "CPF", "Numero do Cupom", "Telefone"
+-- TipoCampo       (nvarchar)       'texto' | 'numero'
+-- Ativo           (bit)
+-- DataCriacao     (datetime2)
```

---

## Entidade ParticipanteSorteio

```
ParticipanteSorteio
+-- Id                  (int, PK)
+-- IdSorteio           (int, FK -> Sorteio)
+-- IdPesquisa          (uniqueidentifier, FK -> Pesquisa)
+-- IdFilial            (int, FK -> Filial)
+-- IdResultado         (uniqueidentifier, FK -> ResultadoPesquisa)
+-- NumeroContribuinte  (nvarchar) - valor digitado pelo participante
+-- DataParticipacao    (datetime2)
```

---

## Fluxo de Cadastro (Backoffice)

1. FILIAL ou MATRIZ acessa /sorteios
2. Clica em "Novo Sorteio"
3. Preenche:
   - Titulo do sorteio
   - Descricao
   - Imagem (upload ou URL)
   - Label do campo (ex: "CPF")
   - Tipo do campo: texto ou numero
4. Salva via POST /api/management/sorteios
5. O sorteio fica disponivel para ser adicionado como step em qualquer pesquisa da filial

---

## Fluxo de Execucao (Participante via QR Code)

Quando o participante chega no step de Sorteio durante a pesquisa:

1. O frontend renderiza o componente step-sorteio
2. Exibe o banner com titulo, descricao e imagem do sorteio
3. Exibe o campo com o label configurado (ex: "Digite seu CPF")
4. O participante digita o valor
5. Ao avancar para o proximo step (ou finalizar):
   - Modo incremental: o valor e enviado imediatamente via POST /api/pesquisas/responder
   - Modo bulk: o valor e acumulado localmente e enviado no POST /api/pesquisas/finalizar
6. O backend salva o registro em ParticipanteSorteio com todos os identificadores

---

## Tela de Participantes (Backoffice)

### Acesso por FILIAL

- Rota: /sorteios/participantes
- Endpoint: GET /api/management/filiais/{id}/sorteios/participantes
- Exibe somente participantes coletados na sua filial

### Acesso por MATRIZ

- Rota: /sorteios/participantes
- Endpoint: GET /api/management/clientes/{id}/sorteios/participantes
- Exibe participantes de todas as filiais da empresa

### Colunas exibidas

| Coluna | Descricao |
|--------|-----------|
| Numero de Contribuinte | Valor digitado pelo participante |
| Data de Participacao | Data e hora do registro |
| Filial | Nome da filial onde a pesquisa foi respondida |
| Pesquisa | Nome da pesquisa que originou o registro |
| Sorteio | Nome do sorteio |

---

## Rastreabilidade

Cada registro de ParticipanteSorteio possui:

- IdFilial - identifica a filial onde a pesquisa foi respondida
- IdPesquisa - identifica qual pesquisa originou o participante
- IdSorteio - identifica qual sorteio foi configurado no step
- IdResultado - identifica a sessao especifica de execucao da pesquisa
- DataParticipacao - timestamp do registro

Isso permite:
- Filtrar participantes por filial, pesquisa ou sorteio
- Auditar a origem de cada participante
- Cruzar com os dados de resposta da pesquisa via IdResultado

---

## Integracao com a Pesquisa

O step de Sorteio e configurado na pesquisa como qualquer outro step:

```
Pesquisa
  |
  +-- PesquisaOrdem (sequencia 1): TipoStep = SimNao
  +-- PesquisaOrdem (sequencia 2): TipoStep = Estrelas
  +-- PesquisaOrdem (sequencia 3): TipoStep = Sorteio, IdSorteio = 42
```

O campo IdSorteio na PesquisaOrdem referencia o sorteio configurado.
O contrato da pesquisa carregado pelo QR Code ja inclui os dados do sorteio
(titulo, descricao, imagem, label, tipo do campo) para que o frontend possa
renderizar o step sem chamadas adicionais.
