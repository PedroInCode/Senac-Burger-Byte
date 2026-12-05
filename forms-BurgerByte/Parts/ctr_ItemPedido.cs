using back_BurgerByte.Model;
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

public partial class ctr_ItemPedido : UserControl
{
    private ItemVenda _itemVenda;

    public ItemVenda ItemVendaAtual { get => _itemVenda; set => _itemVenda = value; }

    public ctr_ItemPedido()
    {
        InitializeComponent();
    }
    private void ctr_ItemPedido_Load(object sender, EventArgs e)
    {
        AtualizarAparenciaItem();
    }

    private void AtualizarAparenciaItem()
    {
        if (ItemVendaAtual == null) return;

        lblNome.Text = ItemVendaAtual.Produto.Nome;
        lblSubtotal.Text = ItemVendaAtual.Subtotal.ToString("C2");
        lblDetalhe.Text = $"{ItemVendaAtual.Quantidade} x {ItemVendaAtual.Produto.Preco:C2}";
    }

}
