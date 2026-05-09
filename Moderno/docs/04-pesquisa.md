# Modulo de Pesquisa

---

## Visao Geral

O modulo de pesquisa e o nucleo do sistema. Permite criar templates de pesquisa com
sequencias livres de steps e executa-los via QR Code de forma completamente anonima.

---

## Tipos de Step (TipoStep)

Uma pesquisa e composta por uma sequencia livre de steps definida pelo criador.
Cada step tem um TipoStep que determina o componente renderizado no frontend.

| TipoStep | Descricao | Requer avaliacao complementar? |
|----------|-----------|:------------------------------:|
| SelecaoPessoa | Lista de pessoas para o participante escolher quem vai avaliar. Se houver apenas uma pessoa, ela e auto-selecionada. | Sim |
| SelecaoProduto | Lista de produtos para o participante escolher qual vai avaliar. Se houver apenas um produto, ele e auto-selecionado. | Sim |
| SimNao | Pergunta direta com resposta Sim ou Nao. Ex: "Voce gostou do atendimento?" | Nao |
| Humor | Selecao de emoji representando estado emocional (otimo, bom, neutro, ruim, pessimo) | Nao |
| Estrelas | Rating de 1 a 5 estrelas. Ex: "Quantas estrelas voce daria a esta loja?" | Nao |
| Indicacao | Campo de texto livre para o participante indicar alguem ou deixar comentario | Nao |
| Sorteio | Exibe banner do sorteio e coleta o Numero de Contribuinte do participante | Nao |

Steps de selecao (SelecaoPessoa, SelecaoProduto) devem obrigatoriamente ser seguidos
de pelo menos um step de avaliacao. A avaliacao registrada fica vinculada a pessoa ou
produto selecionado no step anterior.

---

## Regra de Composicao de Steps

Validacao executada no backoffice ao salvar a pesquisa:

```
Para cada step na sequencia:
  SE tipoStep == SelecaoPessoa OU SelecaoProduto:
    O proximo step DEVE ser SimNao, Humor ou Estrelas
    (pode ter mais de um step de avaliacao em sequencia)
    SE nao houver step de avaliacao apos -> ERRO de validacao
```

Exemplos INVALIDOS:

```
[SelecaoPessoa] -> [Sorteio]         <- falta avaliacao apos selecao
[SelecaoPessoa] -> [SelecaoProduto]  <- falta avaliacao entre selecoes
[SelecaoPessoa] -> (fim)             <- falta avaliacao
```

Exemplos VALIDOS:

```
[SelecaoPessoa] -> [Humor]
[SelecaoPessoa] -> [Humor] -> [Estrelas]
[SimNao] -> [Estrelas] -> [Sorteio]
[SelecaoPessoa] -> [SimNao] -> [SelecaoProduto] -> [Estrelas] -> [Sorteio]
[SimNao: "Gostou da loja?"] -> [Estrelas: "Quantas estrelas?"] -> [Sorteio]
```

---

## Visibilidade de Pesquisas por Criador

| Criador | Quem pode usar | Quem ve os resultados |
|---------|----------------|-----------------------|
| MATRIZ | Todas as filiais da empresa | Somente a MATRIZ (e ADMINISTRADOR) |
| FILIAL | Somente a filial criadora | Somente a FILIAL criadora (e ADMINISTRADOR) |

Implementado via campo CriadoPor na entidade Pesquisa.

Heranca de pesquisa padrao (MATRIZ -> FILIAL):

```
MATRIZ cria pesquisa (IdFilial = null)
         |
         v
  Pesquisa Default da Empresa
         |
    +----+----+
    |         |
 Filial A  Filial B   <- herdam a default (sem pesquisa propria)
    |
 Filial C  <- tem pesquisa propria -> usa a sua
```

Filtro no AppDbContext:

```csharp
.HasQueryFilter(p => p.IdFilial == filialId || p.IdFilial == null)
```

---

## Modos de Salvamento

| Modo | Comportamento | Quando usar |
|------|---------------|-------------|
| Incremental | Cada resposta e enviada ao servidor imediatamente | Conexao estavel, totem fixo |
| Bulk (atomico) | Respostas acumuladas localmente e enviadas todas ao finalizar | Conexao instavel, mobile |

Configurado por filial via ConfiguracaoPesquisaFilial.SalvamentoIncremental.

---

## Fluxo de Execucao via QR Code (100% Anonimo)

Toda execucao de pesquisa e completamente anonima. Nao existe login, credencial ou token
para o participante.

```
[QR Code impresso na filial]
         |
         v
URL: /pesquisa/executar/{qrCodeGuid}
         |
         v
PesquisaExecucaoPage (Angular) - sem autenticacao

1. GET /api/pesquisas/contrato/{qrCodeGuid}  [AllowAnonymous]
   <- ContratoPesquisaDto
      { nomePesquisa, tipoPesquisa, salvamentoIncremental,
        timeoutMinutos, steps[] }

2. POST /api/pesquisas/iniciar  [AllowAnonymous]
   -> { qrCodeGuid }
   <- { idResultado, salvamentoIncremental, totalSteps }

3. SurveyStepFactory monta steps dinamicamente
   com base em TipoStep de cada PesquisaOrdemDto

4. Para cada step respondido:
   SE salvamentoIncremental = true:
     POST /api/pesquisas/responder  [AllowAnonymous]
     -> { idResultado, idPesquisaOrdem, valor, nota, idPessoa, idProduto }
   SE salvamentoIncremental = false:
     Acumula respostas localmente (Angular Signal)

5. POST /api/pesquisas/finalizar  [AllowAnonymous]
   -> { idResultado, respostas?, numeroContribuinte? }
   <- { idResultado, dataFim, mensagem }
```

---

## DTOs de Pesquisa

### ContratoPesquisaDto

```typescript
interface ContratoPesquisaDto {
  idResultado: string;
  qrCodeGuid: string;
  nomePesquisa: string;
  tipoPesquisa: string;
  salvamentoIncremental: boolean;
  timeoutMinutos: number | null;
  ordens: PesquisaOrdemDto[];
}
```

### PesquisaOrdemDto

```typescript
interface PesquisaOrdemDto {
  id: number;
  idPergunta: number;
  htmlPergunta: string;
  descricaoPergunta: string;
  sequencia: number;
  tipoAvalia: 'SimNao' | 'Humor' | 'Estrelas' | 'SelecaoPessoa' | 'SelecaoProduto' | 'Indicacao' | 'Sorteio';
  objeto: string | null;
}
```

### ResponderPerguntaDto

```typescript
interface ResponderPerguntaDto {
  idResultado: string;
  idPesquisaOrdem: number;
  idPergunta: number;
  valor: string | null;
  nota: number | null;
  idPessoa: number | null;
  idProduto: number | null;
}
```

### FinalizarPesquisaDto

```typescript
interface FinalizarPesquisaDto {
  idResultado: string;
  indicacao: string | null;
  respostas: ResponderPerguntaDto[] | null;  // bulk mode
  numeroContribuinte: string | null;          // sorteio
}
```
