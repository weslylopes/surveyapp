# Referencia da API

Base URL: /api
Autenticacao: Authorization: Bearer {token} (exceto rotas marcadas como Anonimo)

---

## AuthController - /api/auth

| Metodo | Rota | Auth | Descricao |
|--------|------|------|-----------|
| POST | /login | Anonimo | Autentica e retorna JWT + perfil |

Request:
```json
{ "login": "usuario", "senha": "senha123" }
```

Response:
```json
{
  "accessToken": "eyJ...",
  "tokenType": "Bearer",
  "expiresIn": 10800,
  "idLogin": 1,
  "tipoAcesso": "FILIAL",
  "idFilial": 5,
  "idCliente": 2
}
```

---

## ManagementController - /api/management

Requer policy Backoffice (FILIAL, MATRIZ, ADMINISTRADOR)

### Clientes

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /clientes | Lista clientes (ADMINISTRADOR) |
| GET | /clientes/{id} | Obtem cliente por ID |
| POST | /clientes | Cria cliente |
| PUT | /clientes/{id} | Atualiza cliente |
| GET | /clientes/{id}/filiais | Lista filiais do cliente |
| GET | /clientes/{id}/sorteios/participantes | Lista participantes de sorteio (MATRIZ) |

### Filiais

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id} | Obtem filial por ID |
| POST | /filiais | Cria filial |
| PUT | /filiais/{id} | Atualiza filial |
| PUT | /filiais/{id}/mobile-config | Atualiza config mobile da filial |

### Pessoas

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/pessoas | Lista pessoas da filial |
| GET | /filiais/{id}/pessoas?nome=X | Busca pessoas por nome |
| GET | /filiais/{id}/pessoas?apenasTurno=true | Lista pessoas do turno atual |
| GET | /pessoas/{id} | Obtem pessoa por ID |
| POST | /pessoas | Cria pessoa |
| PUT | /pessoas/{id} | Atualiza pessoa |
| DELETE | /pessoas/{id} | Inativa pessoa (soft delete) |

### Funcoes

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/funcoes | Lista funcoes da filial |
| GET | /filiais/{id}/funcoes?somenteAtivas=true | Lista somente funcoes ativas |
| POST | /funcoes | Cria funcao |
| PUT | /funcoes/{id} | Atualiza funcao |
| DELETE | /funcoes/{id} | Inativa funcao |

### Perguntas

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/perguntas | Lista perguntas da filial |
| POST | /perguntas | Cria pergunta |
| PUT | /perguntas/{id} | Atualiza pergunta |
| DELETE | /perguntas/{id} | Remove pergunta |

### Produtos

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/produtos | Lista produtos da filial |
| GET | /produtos/{id} | Obtem produto por ID |
| POST | /produtos | Cria produto |
| PUT | /produtos/{id} | Atualiza produto |
| DELETE | /produtos/{id} | Inativa produto (soft delete) |

### Ordens (legado)

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/ordens | Lista ordens da filial (grid) |
| POST | /ordens | Cria ordem |
| PUT | /ordens/{id} | Atualiza ordem |
| DELETE | /ordens/{id} | Remove ordem |

### Sorteios

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/sorteios | Lista sorteios da filial |
| GET | /sorteios/{id} | Obtem sorteio por ID |
| POST | /sorteios | Cria sorteio |
| PUT | /sorteios/{id} | Atualiza sorteio |
| DELETE | /sorteios/{id} | Remove sorteio |
| GET | /filiais/{id}/sorteios/participantes | Lista Numeros de Contribuinte coletados |

---

## PesquisaController - /api/pesquisas

### Gestao de Templates (requer Backoffice)

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | / | Lista pesquisas visiveis ao tenant |
| GET | /{id} | Obtem pesquisa com ordens |
| POST | / | Cria template de pesquisa |
| PUT | /{id}/ordens | Atualiza sequencia de steps |
| DELETE | /{id} | Desativa pesquisa (soft delete) |
| POST | /configuracao-filial | Salva config de execucao por filial |

### Execucao via QR Code (AllowAnonymous)

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /contrato/{qrCodeGuid} | Carrega contrato completo via QR Code |
| POST | /iniciar | Inicia sessao de pesquisa |
| POST | /responder | Salva resposta individual (modo incremental) |
| POST | /finalizar | Finaliza sessao e persiste respostas + participante de sorteio |

---

## AnalyticsController - /api/analytics

Requer policy Backoffice

### Por Filial

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/humor-funcionarios?ano=2025 | Humor por pessoa (ano) |
| GET | /filiais/{id}/estrelas-mensal?ano=2025 | Media mensal de estrelas |
| GET | /filiais/{id}/indicacao-mensal?ano=2025 | Indicacao mensal da filial |
| GET | /filiais/{id}/resumo-humor?ano=2025 | Resumo de humor da filial (ano) |

### Por Pessoa

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/funcionarios/{fid}/indicacao?dataInicial=X&dataFinal=Y | Indicacao por pessoa (periodo) |
| GET | /filiais/{id}/funcionarios/{fid}/humor-periodo?dataInicial=X&dataFinal=Y | Humor por pessoa (periodo) |
| GET | /filiais/{id}/funcionarios/{fid}/estrela-periodo?tipoObjeto=X&dataInicial=X&dataFinal=Y | Media de estrelas por periodo |
| GET | /filiais/{id}/funcionarios/{fid}/indicacao-relacionados?dataInicial=X&dataFinal=Y | Indicacoes relacionadas |

### Por Empresa (MATRIZ)

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /clientes/{id}/dashboard?ano=2025 | Dashboard da matriz (todas as filiais) |

---

## SurveyController - /api/survey

Legado - mantido para compatibilidade. Requer autenticacao Backoffice.

| Metodo | Rota | Descricao |
|--------|------|-----------|
| GET | /filiais/{id}/ordens | Ordens da filial para avaliacao |
| GET | /filiais/{id}/pessoas/selecao?objetoOrdem=X | Pessoas para selecao na pesquisa |
| POST | /respostas | Grava respostas (legado) |
| POST | /rotas/resolver | Resolve rota por tipo de ordem |
