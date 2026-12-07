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

        foreach (var p in _listProdutos)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;

            card.AoAdicionar += Card_AoAdicionar;

            flwProdutos.Controls.Add(card);
        }
    }
    /// <summary>
    /// Metodo que é chamado quando o evento AoAdicionar do card é disparado, adicionando o produto ao pedido.
    /// </summary>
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
    /// <summary>
    /// Método para atualizar a visualização do pedido, incluindo os itens e o total.
    /// </summary>
    private void AtualizarPedido()
    {
        flwItemPedido.Controls.Clear();

        foreach (var p in _pedido.Itens)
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

        if (_pedido.Itens.Count > 0)
        {
            this.btnConfirmarPedido.Enabled = true;
            this.btnConfirmarPedido.BackColor = Color.FromArgb(31, 122, 77);
        }
        else if (_pedido.Itens.Count <= 0)
        {
            this.btnConfirmarPedido.Enabled = false;
            this.btnConfirmarPedido.BackColor = Color.FromArgb(186, 192, 204);
        }
    }
    /// <summary>
    /// Método chamado quando o evento AoRemover do item do pedido é disparado, removendo o item do pedido.
    /// </summary>
    private void Linha_AoRemover(object sender, EventArgs e)
    {
        var linha = (ctr_ItemPedido)sender;

        _pedido.Itens.Remove(linha.ItemVendaAtual);

        AtualizarPedido();
    }

    /// <summary>
    /// Método chamado quando o evento AoAumentar do item do pedido é disparado, aumentando a quantidade do item no pedido.
    /// </summary>
    private void Linha_AoAumentar(object sender, EventArgs e)
    {
        var linha = (ctr_ItemPedido)sender;

        linha.ItemVendaAtual.Quantidade += 1;

        AtualizarPedido();
    }
    /// <summary>
    /// Metodo chamado quando o evento AoDiminuir do item do pedido é disparado, diminuindo a quantidade do item no pedido. Se a quantidade for 1, o item será removido do pedido.
    /// </summary>
    private void Linha_AoDiminuir(object sender, EventArgs e)
    {
        var linha = (ctr_ItemPedido)sender;

        if (linha.ItemVendaAtual.Quantidade == 1)
        {
            _pedido.Itens.Remove(linha.ItemVendaAtual);
        }
        else
        {
            linha.ItemVendaAtual.Quantidade -= 1;
        }

        AtualizarPedido();
    }

    /// <summary>
    /// Método chamado quando o botão de confirmar pedido é clicado, inserindo a venda no banco de dados e limpando o pedido atual.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btnConfirmarPedido_Click(object sender, EventArgs e)
    {
        if (_pedido.Itens.Count > 0)
        {
            _pedido.DataHora = DateTime.Now;

            Venda novaVenda = new Venda
            {
                DataHora = _pedido.DataHora,
                Itens = _pedido.Itens
            };

            try
            {
                int vendaId = VendaRepository.InserirVenda(novaVenda);

                MessageBox.Show($"Pedido confirmado com sucesso! ID da venda: {vendaId}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _pedido = new Venda();
                AtualizarPedido();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inserir venda no banco de dados.\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void btn_Lanches_Click(object sender, EventArgs e)
    {
        List<Produto> lanches = _listProdutos.Where(p => p.Categoria == "Lanches").ToList();

        flwProdutos.Controls.Clear();

        foreach (var p in lanches)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;
            card.AoAdicionar += Card_AoAdicionar;
            flwProdutos.Controls.Add(card);
        }

        AtualizarCoresDosBotoes(btn_Lanches);
    }

    private void btn_Acompanhamentos_Click(object sender, EventArgs e)
    {
        IEnumerable<Produto> acompanhamentos = _listProdutos.Where(p => p.Categoria == "Acompanhamentos").ToList();

        flwProdutos.Controls.Clear();

        foreach (var p in acompanhamentos)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;
            card.AoAdicionar += Card_AoAdicionar;
            flwProdutos.Controls.Add(card);
        }

        AtualizarCoresDosBotoes(btn_Acompanhamentos);
    }

    private void btn_Bebidas_Click(object sender, EventArgs e)
    {
        IEnumerable<Produto> bebidas = _listProdutos.Where(p => p.Categoria == "Bebidas").ToList();

        flwProdutos.Controls.Clear();

        foreach (var p in bebidas)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;
            card.AoAdicionar += Card_AoAdicionar;
            flwProdutos.Controls.Add(card);
        }

        AtualizarCoresDosBotoes(btn_Bebidas);
    }

    private void btn_Sobremesas_Click(object sender, EventArgs e)
    {
        IEnumerable<Produto> sobremesas = _listProdutos.Where(p => p.Categoria == "Sobremesas").ToList();

        flwProdutos.Controls.Clear();

        foreach (var p in sobremesas)
        {
            ctr_ProdutoCard card = new();
            card.ProdutoAtual = p;
            card.AoAdicionar += Card_AoAdicionar;
            flwProdutos.Controls.Add(card);
        }

        AtualizarCoresDosBotoes(btn_Sobremesas);
    }

    private void btn_Todos_Click(object sender, EventArgs e)
    {
        CarregarDadosEMontarVisualizacao();
        AtualizarCoresDosBotoes(btn_Todos);
    }

    private void AtualizarCoresDosBotoes(Button botaoClicado)
    {
        // Resetar a cor de todos os botões para a cor padrão
        btn_Lanches.BackColor = Color.FromArgb(243, 244, 248);
        btn_Acompanhamentos.BackColor = Color.FromArgb(243, 244, 248);
        btn_Bebidas.BackColor = Color.FromArgb(243, 244, 248);
        btn_Sobremesas.BackColor = Color.FromArgb(243, 244, 248);
        btn_Todos.BackColor = Color.FromArgb(243, 244, 248);

        // Resetar a cor do texto de todos os botões para a cor padrão
        btn_Lanches.ForeColor = Color.FromArgb(26, 34, 56);
        btn_Acompanhamentos.ForeColor = Color.FromArgb(26, 34, 56);
        btn_Bebidas.ForeColor = Color.FromArgb(26, 34, 56);
        btn_Sobremesas.ForeColor = Color.FromArgb(26, 34, 56);
        btn_Todos.ForeColor = Color.FromArgb(26, 34, 56);

        // Alterar a cor do botão clicado para indicar que está ativo
        botaoClicado.BackColor = Color.FromArgb(26, 34, 56);
        botaoClicado.ForeColor = Color.White;
    }
}