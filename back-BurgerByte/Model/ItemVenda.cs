
namespace back_BurgerByte.Model;

public class ItemVenda
{
    private int _id;
    private int _vendaId;
    private Produto _produto;
    private int _quantidade;
    private decimal _precoUnitario;

    public int Id { get => _id; set => _id = value; }
    public int VendaId { get => _vendaId; set => _vendaId = value; }
    public Produto Produto { get => _produto; set => _produto = value; }
    public decimal PrecoUnitario { get => _precoUnitario; set => _precoUnitario = value; }
    public int Quantidade
    {
        get => _quantidade;
        set
        {
            if(value <= 0) throw new ArgumentException("A quantidade deve ser maior que zero.");
            _quantidade = value;
        }
    }

    // Expression-bodied property (propriedade com corpo de expressão)
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
