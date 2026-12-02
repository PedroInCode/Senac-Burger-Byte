
using back_BurgerByte.Data;
using back_BurgerByte.Model;
using MySqlConnector;
using System.Data;

namespace back_BurgerByte.Repository;

public class ProdutoRepository
{
    public static IEnumerable<Produto> ListarTodos()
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
