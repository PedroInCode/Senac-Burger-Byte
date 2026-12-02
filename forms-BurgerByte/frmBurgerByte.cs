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

    /// <summary>
    /// Método para montar a visualizacao dos cards
    /// </summary>
    private void CarregarDadosEMontarVisualizacao()
    {
        //IEnumerable - Uma lista somente leitura que desempenha melhor que um List.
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
