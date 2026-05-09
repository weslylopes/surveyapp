# Agente - Assistente de Configuracao de Pesquisa

---

## Responsabilidade

Implementar o Assistente de Configuracao de Pesquisa: um wizard step-by-step que guia
o usuario (FILIAL ou MATRIZ) na criacao de uma pesquisa de forma correta, eliminando
erros de composicao de steps, configuracoes incompletas e sequencias invalidas.

O assistente substitui o formulario livre atual de criacao de pesquisa pela rota /pesquisas.

---

## Documentos de Referencia Obrigatorios

Ler antes de implementar:

- 04-pesquisa.md - regras de composicao de steps, tipos de step, modos de salvamento
- 05-sorteio.md - como o step Sorteio funciona e seus campos
- 06-api.md - endpoints de pesquisa, perguntas, pessoas, produtos e sorteios
- 07-frontend.md - estrutura Angular, guards, lazy loading, SurveyStepFactory
- 08-modelo-dados.md - entidades Pesquisa, PesquisaOrdem, ConfiguracaoPesquisaFilial
- 03-autenticacao.md - perfis FILIAL e MATRIZ, visibilidade de pesquisas por criador

---

## Visao Geral do Assistente

O Assistente de Configuracao e um componente wizard com 5 etapas sequenciais.
O usuario so avanca para a proxima etapa quando a atual estiver valida.
A qualquer momento pode voltar a uma etapa anterior para corrigir.
O progresso e salvo em memoria (Angular Signals) durante a sessao.

```
Etapa 1          Etapa 2          Etapa 3          Etapa 4          Etapa 5
---------        ---------        ---------        ---------        ---------
Identidade  -->  Montagem   -->   Revisao    -->   Configuracao -->  Confirmacao
da Pesquisa      dos Steps        da Sequencia     de Execucao      e Criacao
```

---

## Etapa 1 - Identidade da Pesquisa

Objetivo: definir os dados basicos da pesquisa.

Campos:
- Nome da pesquisa (obrigatorio, max 255 caracteres)
- Descricao (opcional, max 1000 caracteres)
- Tipo da pesquisa (obrigatorio, select):
  - Satisfacao
  - Humor
  - Estrelas

Validacoes:
- Nome nao pode ser vazio
- Tipo deve ser selecionado

Comportamento por perfil:
- FILIAL: pesquisa sera criada para a filial do usuario (IdFilial preenchido automaticamente)
- MATRIZ: pesquisa sera criada como padrao da empresa (IdFilial = null, herdada por todas as filiais)

Informacao exibida ao usuario MATRIZ:
"Esta pesquisa sera disponibilizada para todas as filiais da empresa.
Somente voce podera visualizar os resultados."

Informacao exibida ao usuario FILIAL:
"Esta pesquisa sera exclusiva da sua filial.
Somente voce podera visualizar os resultados."

---

## Etapa 2 - Montagem dos Steps

Objetivo: construir a sequencia de steps da pesquisa de forma visual e guiada.

### Interface

O usuario ve dois paineis:
- Painel esquerdo: catalogo de steps disponiveis (drag or click to add)
- Painel direito: sequencia atual de steps (reordenavel, removivel)

### Steps disponiveis no catalogo

| Icone | TipoStep | Label exibido | Descricao para o usuario |
|-------|----------|---------------|--------------------------|
| pessoa | SelecaoPessoa | Selecionar Pessoa | O participante escolhe quem vai avaliar |
| produto | SelecaoProduto | Selecionar Produto | O participante escolhe qual produto vai avaliar |
| sim-nao | SimNao | Pergunta Sim/Nao | Pergunta direta com resposta Sim ou Nao |
| humor | Humor | Avaliacao de Humor | Participante escolhe um emoji (otimo a pessimo) |
| estrelas | Estrelas | Avaliacao por Estrelas | Participante da de 1 a 5 estrelas |
| texto | Indicacao | Campo de Indicacao | Participante digita um nome ou comentario |
| sorteio | Sorteio | Sorteio/Promocao | Coleta Numero de Contribuinte do participante |

### Configuracao de cada step ao adicionar

Ao adicionar um step, um painel lateral abre para configurar:

**SelecaoPessoa / SelecaoProduto:**
- Nenhuma configuracao adicional necessaria
- Exibe aviso: "Este step deve ser seguido de pelo menos uma avaliacao (Sim/Nao, Humor ou Estrelas)"

**SimNao / Humor / Estrelas:**
- Selecionar pergunta do banco (dropdown com perguntas cadastradas da filial)
- Ou criar nova pergunta inline (abre campo de texto HTML)
- Campo Objeto (opcional): ex: "Atendimento", "Produto", "Loja"

**Indicacao:**
- Nenhuma configuracao adicional
- Texto padrao exibido ao participante: "Deseja indicar alguem?"

**Sorteio:**
- Selecionar sorteio cadastrado (dropdown com sorteios da filial)
- Ou criar novo sorteio inline:
  - Titulo (obrigatorio)
  - Descricao (opcional)
  - Imagem (upload ou URL)
  - Label do campo (ex: "CPF", "Numero do Cupom")
  - Tipo do campo: texto ou numero

### Validacao em tempo real

O assistente exibe alertas visuais na sequencia:

- Alerta VERMELHO: step de selecao sem avaliacao seguinte
  "SelecaoPessoa deve ser seguido de pelo menos uma avaliacao"

- Alerta AMARELO: pesquisa com apenas 1 step
  "Considere adicionar mais steps para uma pesquisa mais completa"

- Alerta VERDE: sequencia valida
  "Sequencia valida. Voce pode avancar."

O botao "Avancar" so e habilitado quando nao houver alertas VERMELHOS.

### Regras de composicao aplicadas em tempo real

```
Ao adicionar ou reordenar um step:
  Para cada step na sequencia:
    SE tipoStep == SelecaoPessoa OU SelecaoProduto:
      Verificar se o proximo step e SimNao, Humor ou Estrelas
      SE nao for -> exibir alerta VERMELHO naquele step
```

---

## Etapa 3 - Revisao da Sequencia

Objetivo: mostrar um preview visual de como a pesquisa sera exibida ao participante.

### Interface

Exibe um simulador da pesquisa no formato mobile (320px de largura).
O usuario pode navegar pelos steps clicando em "Proximo" e "Anterior" no simulador.

Cada step exibe:
- O componente real que sera renderizado (mesmo visual do step-execucao)
- Dados de exemplo (pergunta selecionada, lista de pessoas/produtos da filial)

### Informacoes exibidas fora do simulador

- Total de steps: X
- Steps de selecao: X
- Steps de avaliacao: X
- Tem sorteio: Sim/Nao
- Tempo estimado de resposta: X minutos (calculado como 30 segundos por step)

O usuario pode voltar a Etapa 2 para ajustar ou avancar para Etapa 4.

---

## Etapa 4 - Configuracao de Execucao

Objetivo: definir como a pesquisa sera executada na filial.

Campos:

**Modo de salvamento (obrigatorio):**
- Incremental: cada resposta e enviada ao servidor imediatamente
  Recomendado para: totens fixos com conexao estavel
- Bulk (atomico): respostas enviadas todas ao finalizar
  Recomendado para: dispositivos moveis ou conexao instavel

**Timeout de sessao (opcional):**
- Numero de minutos para expirar uma sessao inativa
- Valor padrao: 10 minutos
- Valor minimo: 1 minuto
- Valor maximo: 60 minutos
- Opcao "Sem timeout" disponivel

**Informacao sobre o QR Code:**
- Exibe aviso: "Apos criar a pesquisa, um QR Code sera gerado automaticamente.
  Voce podera baixar e imprimir o QR Code na tela de gerenciamento de pesquisas."

Validacoes:
- Modo de salvamento deve ser selecionado
- Timeout deve ser um numero entre 1 e 60 (se preenchido)

---

## Etapa 5 - Confirmacao e Criacao

Objetivo: exibir um resumo completo antes de criar a pesquisa.

### Resumo exibido

```
RESUMO DA PESQUISA
------------------
Nome: [nome da pesquisa]
Tipo: [tipo]
Descricao: [descricao ou "Nao informada"]
Visibilidade: [Exclusiva desta filial | Padrao da empresa]

SEQUENCIA DE STEPS ([total] steps)
-----------------------------------
1. [icone] [TipoStep] - [pergunta ou configuracao]
2. [icone] [TipoStep] - [pergunta ou configuracao]
...

CONFIGURACAO DE EXECUCAO
-------------------------
Modo de salvamento: [Incremental | Bulk]
Timeout de sessao: [X minutos | Sem timeout]
```

### Acoes disponiveis

- Botao "Criar Pesquisa": envia os dados para a API e cria a pesquisa
- Botao "Voltar": retorna a Etapa 4
- Botao "Editar Identidade": volta direto para Etapa 1
- Botao "Editar Steps": volta direto para Etapa 2

### Apos criacao bem-sucedida

Exibe tela de sucesso com:
- Mensagem: "Pesquisa criada com sucesso!"
- Preview do QR Code gerado
- Botao "Baixar QR Code" (PNG)
- Botao "Ver pesquisa" (navega para /pesquisas/{id})
- Botao "Criar outra pesquisa" (reinicia o wizard)

---

## Implementacao Frontend

### Componente principal

```
src/app/pages/pesquisas/
+-- pesquisa-wizard/
    +-- pesquisa-wizard.component.ts
    +-- pesquisa-wizard.component.html
    +-- pesquisa-wizard.component.scss
    +-- steps/
    |   +-- wizard-step-identidade/
    |   +-- wizard-step-montagem/
    |   +-- wizard-step-revisao/
    |   +-- wizard-step-configuracao/
    |   +-- wizard-step-confirmacao/
    +-- components/
    |   +-- step-card/              <- card arrastavel do catalogo
    |   +-- step-sequencia-item/    <- item na sequencia com acoes
    |   +-- step-config-panel/      <- painel lateral de configuracao
    |   +-- pesquisa-simulador/     <- preview mobile da pesquisa
    +-- models/
    |   +-- wizard-state.model.ts   <- estado completo do wizard
    +-- services/
        +-- pesquisa-wizard.service.ts <- logica de validacao e estado
```

### Estado do wizard (Angular Signals)

```typescript
// wizard-state.model.ts

interface WizardState {
  etapaAtual: number;  // 1 a 5
  identidade: {
    nome: string;
    descricao: string | null;
    tipoPesquisa: 'Satisfacao' | 'Humor' | 'Estrelas';
  };
  steps: WizardStep[];
  configuracao: {
    salvamentoIncremental: boolean;
    timeoutMinutos: number | null;
  };
}

interface WizardStep {
  id: string;           // uuid local para drag-and-drop
  tipoStep: TipoStep;
  idPergunta: number | null;
  htmlPergunta: string | null;
  objeto: string | null;
  idSorteio: number | null;
  sorteioInline: SorteioInlineData | null;
  sequencia: number;    // calculado automaticamente
  valido: boolean;      // calculado pelo servico de validacao
  erros: string[];      // mensagens de erro especificas
}

interface SorteioInlineData {
  titulo: string;
  descricao: string | null;
  imagem: string | null;
  labelCampo: string;
  tipoCampo: 'texto' | 'numero';
}
```

### Servico de validacao

```typescript
// pesquisa-wizard.service.ts

class PesquisaWizardService {

  // Valida a sequencia completa e retorna erros por step
  validarSequencia(steps: WizardStep[]): ValidationResult

  // Verifica se pode avancar para a proxima etapa
  podeAvancar(etapa: number, state: WizardState): boolean

  // Monta o payload para POST /api/pesquisas
  montarPayload(state: WizardState): CriarPesquisaDto

  // Monta o payload para POST /api/pesquisas/configuracao-filial
  montarConfiguracaoPayload(state: WizardState, idPesquisa: string): SalvarConfiguracaoFilialDto

  // Calcula tempo estimado de resposta
  calcularTempoEstimado(steps: WizardStep[]): number  // em minutos
}
```

### Rota do wizard

```typescript
// app.routes.ts - adicionar:
{
  path: 'pesquisas/nova',
  canActivate: [filialGuard],
  loadComponent: () =>
    import('./pages/pesquisas/pesquisa-wizard/pesquisa-wizard.component')
      .then(m => m.PesquisaWizardComponent)
}
```

O botao "Nova Pesquisa" na pagina /pesquisas navega para /pesquisas/nova.

---

## Implementacao Backend

### Endpoint existente reutilizado

O wizard usa os endpoints ja existentes. Nenhum endpoint novo e necessario para a criacao.

Sequencia de chamadas ao confirmar na Etapa 5:

```
1. Se houver sorteios inline (criados no wizard):
   POST /api/management/sorteios  (para cada sorteio inline)
   -> salva e obtem o IdSorteio gerado

2. POST /api/pesquisas
   -> cria a pesquisa com todos os steps
   -> retorna PesquisaDto com Id e QrCodeGuid

3. POST /api/pesquisas/configuracao-filial
   -> salva modo de salvamento e timeout para a filial
```

### Endpoint de suporte para o wizard (novo)

O wizard precisa carregar dados para popular os dropdowns.
Criar endpoint de contexto que retorna tudo de uma vez:

```
GET /api/pesquisas/wizard/contexto
Authorization: Bearer {token}
```

Response:

```json
{
  "perguntas": [
    { "id": 1, "htmlPergunta": "...", "descricao": "...", "tipoAvalia": "SimNao" }
  ],
  "pessoas": [
    { "id": 1, "nome": "...", "sobrenome": "...", "funcao": "..." }
  ],
  "produtos": [
    { "id": 1, "nome": "...", "descricao": "..." }
  ],
  "sorteios": [
    { "id": 1, "titulo": "...", "descricao": "...", "labelCampo": "...", "tipoCampo": "..." }
  ]
}
```

Implementar em PesquisaController:

```csharp
[HttpGet("wizard/contexto")]
[Authorize(Policy = "Backoffice")]
public async Task<ActionResult<WizardContextoDto>> ObterContextoWizard(CancellationToken ct)
{
    var contexto = await service.ObterContextoWizardAsync(ct);
    return Ok(contexto);
}
```

O TenantContext garante que os dados retornados sao somente da filial/empresa do usuario logado.

---

## Regras de Negocio a Implementar

### RN-01: Validacao de sequencia em tempo real
A cada adicao, remocao ou reordenacao de step, o servico de validacao deve ser chamado
e os erros exibidos imediatamente. O botao "Avancar" da Etapa 2 so e habilitado
quando nao houver erros VERMELHOS.

### RN-02: Pergunta obrigatoria para steps de avaliacao
Steps SimNao, Humor e Estrelas devem ter uma pergunta associada (existente ou criada inline).
O assistente nao permite avancar sem configurar a pergunta.

### RN-03: Sorteio obrigatorio para step Sorteio
O step Sorteio deve ter um sorteio associado (existente ou criado inline).
O assistente nao permite avancar sem configurar o sorteio.

### RN-04: Minimo de 1 step
A pesquisa deve ter pelo menos 1 step para ser criada.

### RN-05: Criacao atomica
Se qualquer chamada da sequencia de criacao falhar (sorteio inline, pesquisa ou configuracao),
o assistente exibe o erro e permite tentar novamente sem perder o estado do wizard.

### RN-06: QrCodeGuid imutavel
O QrCodeGuid e gerado pelo backend na criacao e nunca pode ser alterado.
O wizard exibe o QR Code gerado na tela de sucesso.

### RN-07: CriadoPor automatico
O campo CriadoPor e preenchido automaticamente pelo backend com base no perfil do usuario:
- MATRIZ -> CriadoPor = "MATRIZ"
- FILIAL -> CriadoPor = "FILIAL"
O wizard nao exibe esse campo para o usuario.

---

## Casos de Teste do Assistente

### CT-WIZ-01: Avanca etapa 1 com dados validos
- Dado: nome e tipo preenchidos
- Quando: clica em "Avancar"
- Entao: vai para Etapa 2

### CT-WIZ-02: Nao avanca etapa 1 sem nome
- Dado: nome vazio
- Quando: clica em "Avancar"
- Entao: exibe erro "Nome e obrigatorio", permanece na Etapa 1

### CT-WIZ-03: Alerta vermelho ao adicionar SelecaoPessoa sem avaliacao
- Dado: sequencia com apenas [SelecaoPessoa]
- Quando: usuario visualiza a sequencia
- Entao: alerta vermelho exibido, botao "Avancar" desabilitado

### CT-WIZ-04: Alerta some ao adicionar avaliacao apos selecao
- Dado: sequencia [SelecaoPessoa] com alerta vermelho
- Quando: usuario adiciona step Humor apos SelecaoPessoa
- Entao: alerta vermelho some, botao "Avancar" habilitado

### CT-WIZ-05: Preview do simulador exibe steps na ordem correta
- Dado: sequencia [SelecaoPessoa, Humor, Sorteio]
- Quando: usuario esta na Etapa 3
- Entao: simulador exibe os 3 steps na ordem definida

### CT-WIZ-06: Criacao bem-sucedida exibe QR Code
- Dado: wizard completo e valido
- Quando: usuario clica em "Criar Pesquisa" na Etapa 5
- Entao: chamadas a API executadas em sequencia, tela de sucesso exibida com QR Code

### CT-WIZ-07: Erro na API nao perde estado do wizard
- Dado: wizard completo, API retorna erro 500
- Quando: usuario clica em "Criar Pesquisa"
- Entao: mensagem de erro exibida, estado do wizard preservado, usuario pode tentar novamente

### CT-WIZ-08: Sorteio inline criado antes da pesquisa
- Dado: step Sorteio com sorteio criado inline no wizard
- Quando: usuario confirma na Etapa 5
- Entao: POST /api/management/sorteios executado primeiro, IdSorteio obtido e usado na criacao da pesquisa

### CT-WIZ-09: MATRIZ ve aviso de visibilidade correta
- Dado: usuario MATRIZ na Etapa 1
- Quando: visualiza a etapa
- Entao: exibe "Esta pesquisa sera disponibilizada para todas as filiais da empresa"

### CT-WIZ-10: Reordenacao de steps atualiza validacao
- Dado: sequencia valida [SelecaoPessoa, Humor]
- Quando: usuario move Humor para antes de SelecaoPessoa -> [Humor, SelecaoPessoa]
- Entao: alerta vermelho aparece em SelecaoPessoa (sem avaliacao apos)

---

## Integracao com a Pagina de Pesquisas

A pagina /pesquisas (listagem) deve ser atualizada para:

1. Substituir o botao "Nova Pesquisa" (que abria formulario livre) por link para /pesquisas/nova
2. Manter todas as outras funcionalidades existentes (listar, editar ordens, desativar)
3. Adicionar coluna "QR Code" na listagem com botao de download

---

## Dependencias

O agente deve verificar antes de implementar:

- Perguntas cadastradas: GET /api/management/filiais/{id}/perguntas
- Sorteios cadastrados: GET /api/management/filiais/{id}/sorteios
- Pessoas cadastradas: GET /api/management/filiais/{id}/pessoas
- Produtos cadastrados: GET /api/management/filiais/{id}/produtos

Se a filial nao tiver perguntas cadastradas, o wizard exibe aviso na Etapa 2:
"Voce ainda nao tem perguntas cadastradas. Voce pode criar perguntas inline durante
a montagem da pesquisa ou acessar Cadastros > Perguntas para criar antes."

Se a filial nao tiver sorteios cadastrados e o usuario adicionar step Sorteio,
o wizard abre automaticamente o formulario de criacao inline de sorteio.
