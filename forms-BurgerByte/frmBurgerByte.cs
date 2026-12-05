using back_BurgerByte.Model;
using back_BurgerByte.Repository;
using forms_BurgerByte.Parts;

namespace forms_BurgerByte;

public partial class frmBurgerByte : Form
{

    private List<Produto> _listProdutos;
    private Venda _pedido = new Venda();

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
        this._listProdutos = ProdutoRepository.ListarTodos();

        flwProdutos.Controls.Clear();

        foreach(var p in _listProdutos)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;

            card.AoAdicionar += Card_AoAdicionar;

            flwProdutos.Controls.Add(card);
        }
    }

    public void Card_AoAdicionar(object sender, EventArgs e)
    {
        var card = (ctr_ProdutoCard)sender; 

        Produto produto = card.ProdutoAtual;

        int quantidade = card.Quantidade;

        ItemVenda existente = _pedido.Itens.FirstOrDefault(item => item.Produto.Id == produto.Id)!;

        if (existente == null)
        {
            ItemVenda item = new();
            item.Produto = card.ProdutoAtual;
            item.Quantidade = card.Quantidade;
            item.PrecoUnitario = card.ProdutoAtual.Preco;

            _pedido.Itens.Add(item);
        }
        else
        {
            existente.Quantidade += quantidade;
        }

        AtualizarPedido();

    }

    private void AtualizarPedido()
    {
        flwItemPedido.Controls.Clear();

        foreach(var p in  _pedido.Itens)
        {
            ctr_ItemPedido linha = new();
            linha.ItemVendaAtual = p;

            linha.AoRemover += Linha_AoRemover;
            linha.AoAumentar += Linha_AoAumentar;
            linha.AoDiminuir += Linha_AoDiminuir;

            flwItemPedido.Controls.Add(linha);
        }

        lblTotal.Text = _pedido.vTotal.ToString("C2");
        if (_pedido.Itens.Count > 0) { lblPedidoVazio.Visible = false; }
        else { lblPedidoVazio.Visible = true; }

        lblQtdItens.Text = $"{_pedido.QuatidadeTotal.ToString()} itens";

        if(_pedido.Itens.Count > 0)
        {
            this.btnConfirmarPedido.Enabled = true;
            this.btnConfirmarPedido.BackColor = Color.FromArgb(31, 122, 77);
        }
        else if (_pedido.Itens.Count <= 0)
        {
            this.btnConfirmarPedido.Enabled= false;
            this.btnConfirmarPedido.BackColor = Color.FromArgb(186, 192, 204);
        }
    }

    private void Linha_AoRemover(object sender, EventArgs e)
    {
        var linha = (ctr_ItemPedido)sender;

        _pedido.Itens.Remove(linha.ItemVendaAtual);

        AtualizarPedido();
    }

    private void Linha_AoAumentar(object sender, EventArgs e)
    {
        var linha = (ctr_ItemPedido)sender;

        linha.ItemVendaAtual.Quantidade += 1;

        AtualizarPedido();
    }

    private void Linha_AoDiminuir(object sender, EventArgs e)
    {
        var linha = (ctr_ItemPedido)sender;

        if(linha.ItemVendaAtual.Quantidade == 1)
        {
            _pedido.Itens.Remove(linha.ItemVendaAtual);
        }

        linha.ItemVendaAtual.Quantidade -= 1;


        AtualizarPedido();
    }
}
