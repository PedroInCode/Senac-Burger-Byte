DROP DATABASE IF EXISTS totem_lanchonete;
CREATE DATABASE totem_lanchonete CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE totem_lanchonete;

CREATE TABLE produtos (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    nome           VARCHAR(100)  NOT NULL,
    descricao      VARCHAR(150)  NULL,
    categoria      VARCHAR(30)   NOT NULL,  -- Lanches, Acompanhamentos, Bebidas, Sobremesas
    preco          DECIMAL(10,2) NOT NULL CHECK (preco > 0),
    imagem         VARCHAR(255)  NULL,      -- caminho relativo da imagem, ex: img/xBurger.png
    disponivel     TINYINT(1)    NOT NULL DEFAULT 1
);

CREATE TABLE vendas (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    data_hora   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    total       DECIMAL(10,2) NOT NULL
);

CREATE TABLE itens_venda (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    venda_id        INT           NOT NULL,
    produto_id      INT           NOT NULL,
    quantidade      INT           NOT NULL CHECK (quantidade > 0),
    preco_unitario  DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (venda_id)   REFERENCES vendas(id),
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);

INSERT INTO produtos (nome, descricao, categoria, preco, imagem) VALUES
('X-Burger',          'Pão, carne, queijo e molho especial.',        'Lanches',          18.90, 'img/xBurger.png'),
('X-Bacon',           'Hambúrguer com bacon crocante e queijo.',     'Lanches',          22.50, 'img/xBacon.png'),
('X-Salada',          'Carne, queijo, alface e tomate frescos.',     'Lanches',          19.90, 'img/xSalada.png'),
('Frango Crocante',   'Frango empanado e molho da casa.',            'Lanches',          21.00, 'img/FrangoFrito.png'),
('Batata Frita',      'Porção individual e crocante.',               'Acompanhamentos',  12.00, 'img/BatataFrita.png'),
('Onion Rings',       'Anéis de cebola empanados.',                  'Acompanhamentos',  14.50, 'img/CebolaFrita.png'),
('Nuggets (6 un.)',   'Seis nuggets de frango crocantes.',           'Acompanhamentos',  13.90, 'img/Nuggets.png'),
('Refrigerante Lata', 'Lata 350 ml.',                                'Bebidas',           6.00, 'img/RefrigeranteLata.png'),
('Suco Natural',      'Suco de fruta natural, 300 ml.',              'Bebidas',           8.50, 'img/SucoNatural.png'),
('Milkshake',         'Cremoso, copo de 400 ml.',                    'Bebidas',          15.00, 'img/milkshake.png'),
('Sorvete',           'Casquinha de sorvete cremoso.',               'Sobremesas',        9.00, 'img/casquinha.png'),
('Torta de Maca',     'Torta quente de maçã com canela.',            'Sobremesas',       10.50, 'img/tortaMaca.png');

