USE totem_lanchonete;

DROP PROCEDURE IF EXISTS sp_listar_produtos;
DROP PROCEDURE IF EXISTS sp_inserir_venda;
DROP PROCEDURE IF EXISTS sp_inserir_item_venda;

DELIMITER $$

CREATE PROCEDURE sp_listar_produtos()
BEGIN
    SELECT id, nome, descricao, categoria, preco, imagem, disponivel
    FROM produtos
    WHERE disponivel = 1
    ORDER BY categoria, nome;
END$$

CREATE PROCEDURE sp_inserir_venda(
    IN  p_total    DECIMAL(10,2),
    OUT p_venda_id INT
)
BEGIN
    INSERT INTO vendas (data_hora, total)
    VALUES (NOW(), p_total);

    SET p_venda_id = LAST_INSERT_ID();
END$$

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
