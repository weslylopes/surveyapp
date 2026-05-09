-- Script para inserir dados de teste de pesquisa
-- Usando GUID: 877f5680-b537-4660-bf71-5ac96cda4a7e

DECLARE @pesquisaId UNIQUEIDENTIFIER = '877f5680-b537-4660-bf71-5ac96cda4a7e';
DECLARE @now DATETIME2 = GETUTCDATE();

-- Verificar se já existe cliente com id=1
IF NOT EXISTS (SELECT 1 FROM cliente WHERE idcliente = 1)
BEGIN
    INSERT INTO cliente (razaosocial, nomefantasia, status, datacadastro)
    VALUES ('Empresa Teste', 'Empresa Teste', 1, @now);
END

-- Verificar se já existe filial com id=1
IF NOT EXISTS (SELECT 1 FROM filial WHERE idfilial = 1)
BEGIN
    INSERT INTO filial (razaosocial, nomefantasia, status, datacadastro, idcliente)
    VALUES ('Filial Teste', 'Filial Teste', 1, @now, 1);
END

-- Verificar se já existem perguntas
IF NOT EXISTS (SELECT 1 FROM pergunta WHERE idpergunta IN (999, 998))
BEGIN
    INSERT INTO pergunta (idpergunta, html, descricao)
    VALUES 
        (999, 'Como você classifica este produto?', 'Avaliação de satisfação'),
        (998, 'Qual era seu estado emocional?', 'Avaliação de emoção');
END

-- Inserir pesquisa de teste
IF NOT EXISTS (SELECT 1 FROM pesquisa WHERE id = @pesquisaId)
BEGIN
    INSERT INTO pesquisa (id, id_cliente, id_filial, nome, descricao, tipo_pesquisa, qr_code_guid, ativa, data_criacao)
    VALUES 
        (@pesquisaId, 1, 1, 'Pesquisa de Satisfação', 'Avaliação de satisfação do cliente', 'SimNao', @pesquisaId, 1, @now);
END

-- Inserir ordem das perguntas
IF NOT EXISTS (SELECT 1 FROM pesquisa_ordem WHERE id_pesquisa = @pesquisaId)
BEGIN
    INSERT INTO pesquisa_ordem (id_pesquisa, id_pergunta, sequencia, tipo_avalia, objeto)
    VALUES 
        (@pesquisaId, 999, 1, 'SimNao', NULL),
        (@pesquisaId, 998, 2, 'Humor', NULL);
END

-- Inserir configuração
IF NOT EXISTS (SELECT 1 FROM configuracao_pesquisa_filial WHERE id_pesquisa = @pesquisaId)
BEGIN
    INSERT INTO configuracao_pesquisa_filial (id_filial, id_pesquisa, salvamento_incremental, timeout_minutos, ativa, data_configuracao)
    VALUES (1, @pesquisaId, 1, 30, 1, @now);
END

SELECT 'Dados de teste inseridos com sucesso!' AS Resultado;
