
namespace back_BurgerByte.Model;

public class Venda
{
    private int _id;
    private DateTime _dataHora;
    private List<ItemVenda> _itens = new List<ItemVenda>();

    public int Id { get => _id; set => _id = value; }
    public DateTime DataHora { get => _dataHora; set => _dataHora = value; }
    public List<ItemVenda> Itens { get => _itens; set => _itens = value; }

    //Metodo .Sum() usado para calcular o subtotal de cada item da lista _itens.
    public decimal vTotal => Itens.Sum(item => item.Subtotal);

    public int QuatidadeTotal => Itens.Sum(item => item.Quantidade);
}
