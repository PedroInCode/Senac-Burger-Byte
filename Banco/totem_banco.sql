-- =====================================================
-- Totem de autoatendimento - Script do banco de dados
-- Compativel com MariaDB / MySQL
-- =====================================================

DROP DATABASE IF EXISTS totem_lanchonete;
CREATE DATABASE totem_lanchonete CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE totem_lanchonete;

-- -----------------------------------------------------
-- Produtos do cardapio
-- -----------------------------------------------------
CREATE TABLE produtos (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    nome           VARCHAR(100)  NOT NULL,
    descricao      VARCHAR(150)  NULL,
    categoria      VARCHAR(30)   NOT NULL,  -- Lanches, Acompanhamentos, Bebidas, Sobremesas
    preco          DECIMAL(10,2) NOT NULL CHECK (preco > 0),
    imagem         VARCHAR(255)  NULL,      -- caminho/nome do arquivo (ponto extra)
    disponivel     TINYINT(1)    NOT NULL DEFAULT 1
);

-- -----------------------------------------------------
-- Venda (cabecalho): uma linha por pedido finalizado
-- -----------------------------------------------------
CREATE TABLE vendas (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    data_hora   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    total       DECIMAL(10,2) NOT NULL
);

-- -----------------------------------------------------
-- Itens da venda: uma linha por produto dentro da venda
-- preco_unitario guarda o preco NO MOMENTO da venda,
-- assim mudar o preco do produto depois nao altera vendas antigas
-- -----------------------------------------------------
CREATE TABLE itens_venda (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    venda_id        INT           NOT NULL,
    produto_id      INT           NOT NULL,
    quantidade      INT           NOT NULL CHECK (quantidade > 0),
    preco_unitario  DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (venda_id)   REFERENCES vendas(id),
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);

-- -----------------------------------------------------
-- Dados iniciais para teste
-- -----------------------------------------------------
INSERT INTO produtos (nome, descricao, categoria, preco, imagem) VALUES
('X-Burger',          'Pão, carne, queijo e molho especial.',        'Lanches',          18.90, 'x-burger.png'),
('X-Bacon',           'Hambúrguer com bacon crocante e queijo.',     'Lanches',          22.50, 'x-bacon.png'),
('X-Salada',          'Carne, queijo, alface e tomate frescos.',     'Lanches',          19.90, 'x-salada.png'),
('Frango Crocante',   'Frango empanado e molho da casa.',            'Lanches',          21.00, 'frango.png'),
('Batata Frita',      'Porção individual e crocante.',               'Acompanhamentos',  12.00, 'batata.png'),
('Onion Rings',       'Anéis de cebola empanados.',                  'Acompanhamentos',  14.50, 'onion.png'),
('Nuggets (6 un.)',   'Seis nuggets de frango crocantes.',           'Acompanhamentos',  13.90, 'nuggets.png'),
('Refrigerante Lata', 'Lata 350 ml.',                                'Bebidas',           6.00, 'refri.png'),
('Suco Natural',      'Suco de fruta natural, 300 ml.',              'Bebidas',           8.50, 'suco.png'),
('Milkshake',         'Cremoso, copo de 400 ml.',                    'Bebidas',          15.00, 'milkshake.png'),
('Sorvete',           'Casquinha de sorvete cremoso.',               'Sobremesas',        9.00, 'sorvete.png'),
('Torta de Maca',     'Torta quente de maçã com canela.',            'Sobremesas',       10.50, 'torta.png');

-- -----------------------------------------------------
-- Consultas uteis para conferir durante o desenvolvimento
-- -----------------------------------------------------
-- SELECT * FROM produtos WHERE disponivel = 1 ORDER BY categoria, nome;
-- SELECT * FROM vendas;
-- SELECT v.id, p.nome, i.quantidade, i.preco_unitario
--   FROM itens_venda i
--   JOIN vendas v   ON v.id = i.venda_id
--   JOIN produtos p ON p.id = i.produto_id;
