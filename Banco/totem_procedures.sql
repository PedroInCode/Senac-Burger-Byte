-- =====================================================
-- Totem de autoatendimento - Stored procedures
-- Execute DEPOIS do script totem_banco.sql
-- =====================================================

USE totem_lanchonete;

DROP PROCEDURE IF EXISTS sp_listar_produtos;
DROP PROCEDURE IF EXISTS sp_inserir_venda;
DROP PROCEDURE IF EXISTS sp_inserir_item_venda;

DELIMITER $$

-- -----------------------------------------------------
-- 1) Lista os produtos disponiveis para o cardapio
-- -----------------------------------------------------
CREATE PROCEDURE sp_listar_produtos()
BEGIN
    SELECT id, nome, descricao, categoria, preco, imagem, disponivel
    FROM produtos
    WHERE disponivel = 1
    ORDER BY categoria, nome;
END$$

-- -----------------------------------------------------
-- 2) Insere o cabecalho da venda e devolve o id gerado
--    (o id volta pelo parametro OUT p_venda_id)
-- -----------------------------------------------------
CREATE PROCEDURE sp_inserir_venda(
    IN  p_total    DECIMAL(10,2),
    OUT p_venda_id INT
)
BEGIN
    INSERT INTO vendas (data_hora, total)
    VALUES (NOW(), p_total);

    SET p_venda_id = LAST_INSERT_ID();
END$$

-- -----------------------------------------------------
-- 3) Insere um item da venda
--    O preco unitario vem da tabela produtos (fonte confiavel),
--    e nao do que a tela enviou
-- -----------------------------------------------------
CREATE PROCEDURE sp_inserir_item_venda(
    IN p_venda_id   INT,
    IN p_produto_id INT,
    IN p_quantidade INT
)
BEGIN
    INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario)
    SELECT p_venda_id, id, p_quantidade, preco
    FROM produtos
    WHERE id = p_produto_id;
END$$

DELIMITER ;

-- -----------------------------------------------------
-- Testes rapidos (descomente para experimentar)
-- -----------------------------------------------------
-- CALL sp_listar_produtos();
-- CALL sp_inserir_venda(37.80, @id);
-- SELECT @id;
-- CALL sp_inserir_item_venda(@id, 1, 2);
-- SELECT * FROM itens_venda;
