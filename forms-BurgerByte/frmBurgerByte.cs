using back_BurgerByte.Model;
using back_BurgerByte.Repository;
using forms_BurgerByte.Parts;

namespace forms_BurgerByte;

public partial class frmBurgerByte : Form
{
    public frmBurgerByte()
    {
        InitializeComponent();
    }

    private void frmBurgerByte_Load(object sender, EventArgs e)
    {
        CarregarDadosEMontarVisualizacao();
    }

    private void CarregarDadosEMontarVisualizacao()
    {
        IEnumerable<Produto> listaProdutos = ProdutoRepository.ListarTodos();

        flwProdutos.Controls.Clear();

        foreach(var p in listaProdutos)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;

            flwProdutos.Controls.Add(card);
        }
    }
}
