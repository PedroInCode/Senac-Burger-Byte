using back_BurgerByte.Model;
using back_BurgerByte.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms_BurgerByte.Parts;

public partial class ctr_ProdutoCard : UserControl
{
    private Produto _produtoAtual;
    public Produto ProdutoAtual { get => _produtoAtual; set => _produtoAtual = value; }

    private Color CategoriaLanches = Color.FromArgb(255, 241, 208);
    private Color CategoriaAcompanhamentos = Color.FromArgb(221, 243, 228);
    private Color CategoriaBebidas = Color.FromArgb(214, 231, 251);
    private Color CategoriaSobremesas = Color.FromArgb(243, 221, 240);

    public EventHandler AoAdicionar;
    public int Quantidade => (int)nudQuantidade.Value;

    public ctr_ProdutoCard()
    {
        InitializeComponent();
    }
    private void ctr_ProdutoCard_Load(object sender, EventArgs e)
    {
        AtualizarAparenciaCard();
    }

    private void btnAdicionar_Click(object sender, EventArgs e)
    {
        AoAdicionar?.Invoke(this, EventArgs.Empty);
        this.nudQuantidade.Value = 1;
    }

    /// <summary>
    /// Atualiza a aparencia dos cards conforme as caracteristicas do Produto
    /// </summary>
    private void AtualizarAparenciaCard()
    {
        if (ProdutoAtual == null) return;

        this.lblNome.Text = ProdutoAtual.Nome;
        this.lblDescricao.Text = ProdutoAtual.Descricao;
        this.lblPreco.Text = ProdutoAtual.Preco.ToString("C2");

        this.picProduto.BackColor = ProdutoAtual.Categoria switch
        {
            "Lanches" => CategoriaLanches,
            "Acompanhamentos" => CategoriaAcompanhamentos,
            "Bebidas" => CategoriaBebidas,
            "Sobremesas" => CategoriaSobremesas,
            _ => this.picProduto.BackColor
        };

        if (!string.IsNullOrWhiteSpace(ProdutoAtual.Imagem))
        {
            this.picProduto.Image = Image.FromFile(ProdutoAtual.Imagem);
        }
    }

}
