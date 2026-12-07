using back_BurgerByte.Data;
using back_BurgerByte.Model;
using MySqlConnector;

namespace back_BurgerByte.Repository;

public class VendaRepository
{
    /// <summary>
    /// Metodo para inserir uma venda no banco de dados e retornar o ID da venda inserida.
    /// </summary>
    public static int InserirVenda(Venda venda)
    {
        using (var cmd = new MySqlCommand("sp_inserir_venda"))
        {
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_total", venda.vTotal);

            int result = Banco.ExecutarComandoRetornandoId(cmd);

            if (result != null && int.TryParse(result.ToString(), out int vendaId))
            {
                InserirItensVenda(vendaId, venda.Itens);
                return vendaId;
            }
            else
            {
                throw new Exception("Erro ao inserir a venda e obter o ID.");
            }
        }
    }

    /// <summary>
    /// Método para inserir os itens de uma venda no banco de dados.
    /// </summary>
    public static void InserirItensVenda(int vendaId, List<ItemVenda> itens)
    {
        foreach (var item in itens)
        {
            using (var cmd = new MySqlCommand("sp_inserir_item_venda"))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_venda_id", vendaId);
                cmd.Parameters.AddWithValue("@p_produto_id", item.Produto.Id);
                cmd.Parameters.AddWithValue("@p_quantidade", item.Quantidade);
                cmd.Parameters.AddWithValue("@p_preco_unitario", item.PrecoUnitario);

                int itemId = Banco.ExecutarComandoRetornandoId(cmd);

                if (itemId <= 0)
                {
                    throw new Exception("Erro ao inserir o item da venda.");
                }
            }
        }
    }
}
