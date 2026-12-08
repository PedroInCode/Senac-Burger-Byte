# 🍔 BurgerPoint

Um totem de autoatendimento de lanchonete feito em **C# com Windows Forms**. O cliente escolhe os produtos, monta o pedido na tela e confirma, e a venda fica registrada no banco de dados.

---

## O que dá pra fazer

- Ver o cardápio, que vem direto do banco de dados
- Filtrar os produtos por categoria (lanches, acompanhamentos, bebidas e sobremesas)
- Escolher a quantidade e adicionar ao pedido
- Aumentar, diminuir ou remover itens do pedido
- Acompanhar o total e a quantidade de itens em tempo real
- Confirmar o pedido e registrar a venda no banco

## Como rodar

**O que você precisa:** Visual Studio, MySQL ou MariaDB e o pacote NuGet `MySqlConnector` (o Visual Studio instala sozinho ao compilar).

1. Baixe o projeto:
   ```
   git clone [PREENCHER: link do repositório]
   ```
2. Abra o MySQL Workbench (ou outro programa de banco) e execute, nesta ordem, os arquivos da pasta `banco`:
   - `totem_banco.sql`
   - `totem_procedures.sql`
   
3. No arquivo `Data/Banco.cs`, coloque os dados do seu servidor na `stringDeConexao` (servidor, usuário e senha).
   
5. Abra a solução no Visual Studio e aperte **F5**.

> O `totem_banco.sql` apaga e recria o banco `totem_lanchonete`. Se você já tiver dados nele, faça um backup antes.

## Um pouco de como funciona

- Cada produto aparece num **cartão** e cada item do pedido numa **linha**. Os dois são controles criados por mim (UserControl).
- Os cartões avisam o formulário quando alguém clica em "Adicionar", e o formulário atualiza o pedido.
- Se o mesmo produto for adicionado de novo, a quantidade é somada, em vez de criar outra linha.
- Ao confirmar, a venda e os itens são gravados juntos, usando uma **transação**: se algo falhar no meio do caminho, nada fica salvo pela metade.
- As imagens ficam na pasta `img`, e o banco guarda só o caminho de cada uma (por exemplo `img/xBurger.png`).

## Organização das pastas

| Pasta | O que tem |
|---|---|
| `Data` | Conexão com o banco |
| `Model` | Classes de dados: Produto, Venda e ItemVenda |
| `Repository` | Leitura dos produtos e gravação da venda |
| `Parts` | Cartão de produto e linha do pedido |
| `img` | Imagens dos produtos |
| `banco` | Scripts SQL |

## Telas

<img width="1066" height="624" alt="Captura de tela 2026-12-08 091605" src="https://github.com/user-attachments/assets/6f1dca88-9eaa-448c-82f8-d7244e40a103" />

<img width="1063" height="624" alt="Captura de tela 2026-12-08 091626" src="https://github.com/user-attachments/assets/4e31111f-5d14-4206-b4fa-e94586671435" />

---
