using back_BurgerByte.Data;
using back_BurgerByte.Model;
using MySqlConnector;
using System.Data;

namespace back_BurgerByte.Repository;

public class ProdutoRepository
{
    /// <summary>
    /// Pega todos os produtos cadastrados no banco de dados e retorna uma lista de objetos Produto.
    /// </summary>
    public static List<Produto> ListarTodos()
    {
        List<Produto> produtos = new List<Produto>();

        using(var cmd = new MySqlCommand("sp_listar_produtos"))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            using(var reader = Banco.ExecutarConsulta(cmd))
            {
                while (reader.Read())
                {
                    produtos.Add(MapearProduto(reader));
                }
            }
        }

        return produtos;
    }

      /// <summary>
    /// Mapeia os campos do MySqlDataReader para um objeto Produto.
    /// </summary>
    private static Produto MapearProduto(MySqlDataReader reader)
    {
        int id = reader.GetInt32("id");
        string nome = ValidarCampo(reader["nome"]);
        string descricao = ValidarCampo(reader["descricao"]);
        string categoria = ValidarCampo(reader["categoria"]);
        decimal preco = reader.GetDecimal("preco");
        string imagem = ValidarCampo(reader["imagem"]);
        bool disponivel = reader.GetBoolean("disponivel");

        return new Produto(id, nome, descricao, categoria, preco, imagem, disponivel);
    }
    /// <summary>
    /// Método para validar os campos dos banco de dados, caso seja nulo ou DbNull
    /// </summary>
    private static string ValidarCampo(object campo)
    {
        if (campo == DBNull.Value || campo == null)
        {
            return "";
        }
        else
        {
            return campo.ToString();
        }
    }
}
