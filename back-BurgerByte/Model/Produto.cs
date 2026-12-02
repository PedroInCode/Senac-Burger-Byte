
namespace back_BurgerByte.Model;

public class Produto
{
    // Propriedades Privadas
    private int _id;
    private string _nome;
    private string _categoria;
    private decimal _preco;
    private string _imagem;
    private bool _disponivel;

    // Propriedades Públicas 
    public int Id { get => _id; set => _id = value; }
    public string Nome { get => _nome; set => _nome = value; }
    public string Categoria { get => _categoria; set => _categoria = value; }
    public decimal Preco { get => _preco; set => _preco = value; }
    public string Imagem { get => _imagem; set => _imagem = value; }
    public bool Disponivel { get => _disponivel; set => _disponivel = value; }

    // Construtor com ID
    public Produto(int id, string nome, string categoria, decimal preco, string urlImage1, bool statusProduto1)
    {
        Id = id;
        Nome = nome;
        Categoria = categoria;
        Preco = preco;
        Imagem = urlImage1;
        Disponivel = statusProduto1;
    }

    //Construtor sem Id
    public Produto(string nome, string categoria, decimal preco, string urlImage1, bool statusProduto1)
    {
        Nome = nome;
        Categoria = categoria;
        Preco = preco;
        Imagem = urlImage1;
        Disponivel = statusProduto1;
    }
}
