-- Script de inicialização do banco de dados SisReport

-- Criar sequências para autoincremento
CREATE SEQUENCE cliente_idcliente_seq;
CREATE SEQUENCE filial_idfilial_seq;
CREATE SEQUENCE funcao_idfuncao_seq;
CREATE SEQUENCE funcionario_idfuncionario_seq;
CREATE SEQUENCE login_idlogin_seq;
CREATE SEQUENCE ordem_idordem_seq;
CREATE SEQUENCE pergunta_idpergunta_seq;
CREATE SEQUENCE principal_idprincipal_seq;
CREATE SEQUENCE produtos_idprodutos_seq;
CREATE SEQUENCE promocao_idpromocao_seq;

-- Criar tabelas (adicione suas definições de tabelas aqui)
-- Exemplo básico - ajuste conforme sua necessidade

-- Tabela cliente
CREATE TABLE IF NOT EXISTS public.cliente (
    idcliente INTEGER PRIMARY KEY DEFAULT nextval('cliente_idcliente_seq'),
    nome VARCHAR(255) NOT NULL,
    cnpj VARCHAR(18),
    ativo BOOLEAN DEFAULT true,
    datacriacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela filial
CREATE TABLE IF NOT EXISTS public.filial (
    idfilial INTEGER PRIMARY KEY DEFAULT nextval('filial_idfilial_seq'),
    idcliente INTEGER REFERENCES public.cliente(idcliente),
    nome VARCHAR(255) NOT NULL,
    cnpj VARCHAR(18),
    ativo BOOLEAN DEFAULT true,
    datacriacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela funcao
CREATE TABLE IF NOT EXISTS public.funcao (
    idfuncao INTEGER PRIMARY KEY DEFAULT nextval('funcao_idfuncao_seq'),
    nome VARCHAR(100) NOT NULL,
    descricao TEXT,
    ativo BOOLEAN DEFAULT true
);

-- Tabela funcionario
CREATE TABLE IF NOT EXISTS public.funcionario (
    idfuncionario INTEGER PRIMARY KEY DEFAULT nextval('funcionario_idfuncionario_seq'),
    idfilial INTEGER REFERENCES public.filial(idfilial),
    idfuncao INTEGER REFERENCES public.funcao(idfuncao),
    nome VARCHAR(255) NOT NULL,
    cpf VARCHAR(14),
    funcao VARCHAR(100),
    ativo BOOLEAN DEFAULT true,
    datacriacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela login
CREATE TABLE IF NOT EXISTS public.login (
    idlogin INTEGER PRIMARY KEY DEFAULT nextval('login_idlogin_seq'),
    loginnome VARCHAR(100) NOT NULL UNIQUE,
    senha VARCHAR(255) NOT NULL,
    tipoacesso VARCHAR(50),
    idavalia INTEGER,
    idfilial INTEGER REFERENCES public.filial(idfilial),
    idcliente INTEGER REFERENCES public.cliente(idcliente),
    datacriacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela pergunta
CREATE TABLE IF NOT EXISTS public.pergunta (
    idpergunta INTEGER PRIMARY KEY DEFAULT nextval('pergunta_idpergunta_seq'),
    descricao TEXT NOT NULL,
    tipopergunta VARCHAR(50),
    ativo BOOLEAN DEFAULT true
);

-- Tabela ordem
CREATE TABLE IF NOT EXISTS public.ordem (
    idordem INTEGER PRIMARY KEY DEFAULT nextval('ordem_idordem_seq'),
    idpergunta INTEGER REFERENCES public.pergunta(idpergunta),
    sequencia INTEGER,
    ativo BOOLEAN DEFAULT true
);

-- Tabela principal (principal de pesquisas)
CREATE TABLE IF NOT EXISTS public.principal (
    idprincipal INTEGER PRIMARY KEY DEFAULT nextval('principal_idprincipal_seq'),
    idcliente INTEGER REFERENCES public.cliente(idcliente),
    idfilial INTEGER REFERENCES public.filial(idfilial),
    idobjeto INTEGER,
    data TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    objeto VARCHAR(100),
    tipopesquisa VARCHAR(50),
    nota VARCHAR(10),
    indicacao VARCHAR(10)
);

-- Tabela produtos
CREATE TABLE IF NOT EXISTS public.produtos (
    idprodutos INTEGER PRIMARY KEY DEFAULT nextval('produtos_idprodutos_seq'),
    nome VARCHAR(255) NOT NULL,
    descricao TEXT,
    preco DECIMAL(10,2),
    ativo BOOLEAN DEFAULT true
);

-- Tabela promocao
CREATE TABLE IF NOT EXISTS public.promocao (
    idpromocao INTEGER PRIMARY KEY DEFAULT nextval('promocao_idpromocao_seq'),
    idfilial INTEGER REFERENCES public.filial(idfilial),
    descricao TEXT,
    datainicio DATE,
    datafim DATE,
    ativo BOOLEAN DEFAULT true
);

-- Atualizar sequências com valores atuais
SELECT setval('cliente_idcliente_seq', COALESCE((SELECT MAX(idcliente) FROM public.cliente), 1));
SELECT setval('filial_idfilial_seq', COALESCE((SELECT MAX(idfilial) FROM public.filial), 1));
SELECT setval('funcao_idfuncao_seq', COALESCE((SELECT MAX(idfuncao) FROM public.funcao), 1));
SELECT setval('funcionario_idfuncionario_seq', COALESCE((SELECT MAX(idfuncionario) FROM public.funcionario), 1));
SELECT setval('login_idlogin_seq', COALESCE((SELECT MAX(idlogin) FROM public.login), 1));
SELECT setval('ordem_idordem_seq', COALESCE((SELECT MAX(idordem) FROM public.ordem), 1));
SELECT setval('pergunta_idpergunta_seq', COALESCE((SELECT MAX(idpergunta) FROM public.pergunta), 1));
SELECT setval('principal_idprincipal_seq', COALESCE((SELECT MAX(idprincipal) FROM public.principal), 1));
SELECT setval('produtos_idprodutos_seq', COALESCE((SELECT MAX(idprodutos) FROM public.produtos), 1));
SELECT setval('promocao_idpromocao_seq', COALESCE((SELECT MAX(idpromocao) FROM public.promocao), 1));
