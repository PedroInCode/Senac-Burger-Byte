namespace forms_BurgerByte
{
    partial class frmBurgerByte
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBurgerByte));
            pnl_Topo = new Panel();
            picIconForms = new PictureBox();
            lbl_Subtitulo = new Label();
            lbl_Titulo = new Label();
            tlpPainelGeral = new TableLayoutPanel();
            pnl_Esquerda = new Panel();
            flwProdutos = new FlowLayoutPanel();
            flpFiltros = new FlowLayoutPanel();
            btn_Todos = new back_BurgerByte.Controls.BotaoArredondado();
            btn_Lanches = new back_BurgerByte.Controls.BotaoArredondado();
            btn_Acompanhamentos = new back_BurgerByte.Controls.BotaoArredondado();
            btn_Bebidas = new back_BurgerByte.Controls.BotaoArredondado();
            btn_Sobremesas = new back_BurgerByte.Controls.BotaoArredondado();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            pnl_Direita = new Panel();
            btnConfirmarPedido = new back_BurgerByte.Controls.BotaoArredondado();
            lblTotal = new Label();
            lblTotalTexto = new Label();
            panel1 = new Panel();
            flwItemPedido = new FlowLayoutPanel();
            lblPedidoVazio = new Label();
            lblQtdItens = new Label();
            lblPedidoTitulo = new Label();
            pnl_Topo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picIconForms).BeginInit();
            tlpPainelGeral.SuspendLayout();
            pnl_Esquerda.SuspendLayout();
            flpFiltros.SuspendLayout();
            pnl_Direita.SuspendLayout();
            flwItemPedido.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_Topo
            // 
            pnl_Topo.BackColor = Color.FromArgb(26, 34, 56);
            pnl_Topo.Controls.Add(picIconForms);
            pnl_Topo.Controls.Add(lbl_Subtitulo);
            pnl_Topo.Controls.Add(lbl_Titulo);
            pnl_Topo.Dock = DockStyle.Top;
            pnl_Topo.Location = new Point(0, 0);
            pnl_Topo.Name = "pnl_Topo";
            pnl_Topo.Size = new Size(1068, 88);
            pnl_Topo.TabIndex = 0;
            // 
            // picIconForms
            // 
            picIconForms.Image = Properties.Resources.IconBurgerByte;
            picIconForms.Location = new Point(15, 16);
            picIconForms.Name = "picIconForms";
            picIconForms.Size = new Size(51, 50);
            picIconForms.SizeMode = PictureBoxSizeMode.Zoom;
            picIconForms.TabIndex = 3;
            picIconForms.TabStop = false;
            // 
            // lbl_Subtitulo
            // 
            lbl_Subtitulo.AutoSize = true;
            lbl_Subtitulo.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Subtitulo.ForeColor = Color.FromArgb(107, 116, 136);
            lbl_Subtitulo.Location = new Point(72, 47);
            lbl_Subtitulo.Name = "lbl_Subtitulo";
            lbl_Subtitulo.Size = new Size(158, 15);
            lbl_Subtitulo.TabIndex = 2;
            lbl_Subtitulo.Text = "Totem de autoatendimento";
            // 
            // lbl_Titulo
            // 
            lbl_Titulo.AutoSize = true;
            lbl_Titulo.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Titulo.ForeColor = Color.White;
            lbl_Titulo.Location = new Point(72, 22);
            lbl_Titulo.Name = "lbl_Titulo";
            lbl_Titulo.Size = new Size(133, 19);
            lbl_Titulo.TabIndex = 1;
            lbl_Titulo.Text = "BURGER POINT";
            // 
            // tlpPainelGeral
            // 
            tlpPainelGeral.BackColor = Color.FromArgb(243, 244, 248);
            tlpPainelGeral.ColumnCount = 2;
            tlpPainelGeral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPainelGeral.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            tlpPainelGeral.Controls.Add(pnl_Esquerda, 0, 0);
            tlpPainelGeral.Controls.Add(pnl_Direita, 1, 0);
            tlpPainelGeral.Dock = DockStyle.Fill;
            tlpPainelGeral.Location = new Point(0, 88);
            tlpPainelGeral.Name = "tlpPainelGeral";
            tlpPainelGeral.RowCount = 1;
            tlpPainelGeral.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPainelGeral.Size = new Size(1068, 509);
            tlpPainelGeral.TabIndex = 1;
            // 
            // pnl_Esquerda
            // 
            pnl_Esquerda.Controls.Add(flwProdutos);
            pnl_Esquerda.Controls.Add(flpFiltros);
            pnl_Esquerda.Controls.Add(lblSubtitulo);
            pnl_Esquerda.Controls.Add(lblTitulo);
            pnl_Esquerda.Dock = DockStyle.Fill;
            pnl_Esquerda.Location = new Point(3, 3);
            pnl_Esquerda.Name = "pnl_Esquerda";
            pnl_Esquerda.Size = new Size(722, 503);
            pnl_Esquerda.TabIndex = 0;
            // 
            // flwProdutos
            // 
            flwProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flwProdutos.AutoScroll = true;
            flwProdutos.Location = new Point(20, 120);
            flwProdutos.Name = "flwProdutos";
            flwProdutos.Size = new Size(682, 363);
            flwProdutos.TabIndex = 3;
            // 
            // flpFiltros
            // 
            flpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpFiltros.Controls.Add(btn_Todos);
            flpFiltros.Controls.Add(btn_Lanches);
            flpFiltros.Controls.Add(btn_Acompanhamentos);
            flpFiltros.Controls.Add(btn_Bebidas);
            flpFiltros.Controls.Add(btn_Sobremesas);
            flpFiltros.Location = new Point(20, 78);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Size = new Size(682, 34);
            flpFiltros.TabIndex = 2;
            // 
            // btn_Todos
            // 
            btn_Todos.BackColor = Color.FromArgb(26, 34, 56);
            btn_Todos.CorBorda = Color.FromArgb(227, 229, 236);
            btn_Todos.EspessuraBorda = 1;
            btn_Todos.FlatAppearance.BorderSize = 0;
            btn_Todos.FlatStyle = FlatStyle.Flat;
            btn_Todos.ForeColor = Color.White;
            btn_Todos.Location = new Point(0, 0);
            btn_Todos.Margin = new Padding(0, 0, 8, 0);
            btn_Todos.Name = "btn_Todos";
            btn_Todos.Raio = 15;
            btn_Todos.Size = new Size(60, 30);
            btn_Todos.TabIndex = 0;
            btn_Todos.Text = "Todos";
            btn_Todos.UseVisualStyleBackColor = false;
            btn_Todos.Click += btn_Todos_Click;
            // 
            // btn_Lanches
            // 
            btn_Lanches.CorBorda = Color.FromArgb(227, 229, 236);
            btn_Lanches.EspessuraBorda = 1;
            btn_Lanches.FlatAppearance.BorderSize = 0;
            btn_Lanches.FlatStyle = FlatStyle.Flat;
            btn_Lanches.Location = new Point(68, 0);
            btn_Lanches.Margin = new Padding(0, 0, 8, 0);
            btn_Lanches.Name = "btn_Lanches";
            btn_Lanches.Raio = 15;
            btn_Lanches.Size = new Size(75, 30);
            btn_Lanches.TabIndex = 1;
            btn_Lanches.Text = "Lanches";
            btn_Lanches.UseVisualStyleBackColor = true;
            btn_Lanches.Click += btn_Lanches_Click;
            // 
            // btn_Acompanhamentos
            // 
            btn_Acompanhamentos.CorBorda = Color.FromArgb(227, 229, 236);
            btn_Acompanhamentos.EspessuraBorda = 1;
            btn_Acompanhamentos.FlatAppearance.BorderSize = 0;
            btn_Acompanhamentos.FlatStyle = FlatStyle.Flat;
            btn_Acompanhamentos.Location = new Point(151, 0);
            btn_Acompanhamentos.Margin = new Padding(0, 0, 8, 0);
            btn_Acompanhamentos.Name = "btn_Acompanhamentos";
            btn_Acompanhamentos.Raio = 15;
            btn_Acompanhamentos.Size = new Size(130, 30);
            btn_Acompanhamentos.TabIndex = 2;
            btn_Acompanhamentos.Text = "Acompanhamentos";
            btn_Acompanhamentos.UseVisualStyleBackColor = true;
            btn_Acompanhamentos.Click += btn_Acompanhamentos_Click;
            // 
            // btn_Bebidas
            // 
            btn_Bebidas.CorBorda = Color.FromArgb(227, 229, 236);
            btn_Bebidas.EspessuraBorda = 1;
            btn_Bebidas.FlatAppearance.BorderSize = 0;
            btn_Bebidas.FlatStyle = FlatStyle.Flat;
            btn_Bebidas.Location = new Point(289, 0);
            btn_Bebidas.Margin = new Padding(0, 0, 8, 0);
            btn_Bebidas.Name = "btn_Bebidas";
            btn_Bebidas.Raio = 15;
            btn_Bebidas.Size = new Size(60, 30);
            btn_Bebidas.TabIndex = 3;
            btn_Bebidas.Text = "Bebidas";
            btn_Bebidas.UseVisualStyleBackColor = true;
            btn_Bebidas.Click += btn_Bebidas_Click;
            // 
            // btn_Sobremesas
            // 
            btn_Sobremesas.CorBorda = Color.FromArgb(227, 229, 236);
            btn_Sobremesas.EspessuraBorda = 1;
            btn_Sobremesas.FlatAppearance.BorderSize = 0;
            btn_Sobremesas.FlatStyle = FlatStyle.Flat;
            btn_Sobremesas.Location = new Point(357, 0);
            btn_Sobremesas.Margin = new Padding(0, 0, 8, 0);
            btn_Sobremesas.Name = "btn_Sobremesas";
            btn_Sobremesas.Raio = 15;
            btn_Sobremesas.Size = new Size(90, 30);
            btn_Sobremesas.TabIndex = 4;
            btn_Sobremesas.Text = "Sobremesas";
            btn_Sobremesas.UseVisualStyleBackColor = true;
            btn_Sobremesas.Click += btn_Sobremesas_Click;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(107, 116, 136);
            lblSubtitulo.Location = new Point(20, 46);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(302, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Selecione os produtos e informe a quantidade desejada.";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(26, 34, 56);
            lblTitulo.Location = new Point(20, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(192, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Monte seu pedido";
            // 
            // pnl_Direita
            // 
            pnl_Direita.BackColor = Color.White;
            pnl_Direita.Controls.Add(btnConfirmarPedido);
            pnl_Direita.Controls.Add(lblTotal);
            pnl_Direita.Controls.Add(lblTotalTexto);
            pnl_Direita.Controls.Add(panel1);
            pnl_Direita.Controls.Add(flwItemPedido);
            pnl_Direita.Controls.Add(lblQtdItens);
            pnl_Direita.Controls.Add(lblPedidoTitulo);
            pnl_Direita.Location = new Point(731, 3);
            pnl_Direita.Name = "pnl_Direita";
            pnl_Direita.Size = new Size(334, 503);
            pnl_Direita.TabIndex = 1;
            // 
            // btnConfirmarPedido
            // 
            btnConfirmarPedido.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnConfirmarPedido.BackColor = Color.FromArgb(186, 192, 204);
            btnConfirmarPedido.CorBorda = Color.FromArgb(227, 229, 236);
            btnConfirmarPedido.Enabled = false;
            btnConfirmarPedido.EspessuraBorda = 0;
            btnConfirmarPedido.FlatAppearance.BorderSize = 0;
            btnConfirmarPedido.FlatStyle = FlatStyle.Flat;
            btnConfirmarPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmarPedido.ForeColor = Color.White;
            btnConfirmarPedido.Location = new Point(20, 386);
            btnConfirmarPedido.Name = "btnConfirmarPedido";
            btnConfirmarPedido.Raio = 15;
            btnConfirmarPedido.Size = new Size(294, 46);
            btnConfirmarPedido.TabIndex = 6;
            btnConfirmarPedido.Text = "ConfirmarPedido";
            btnConfirmarPedido.UseVisualStyleBackColor = false;
            btnConfirmarPedido.Click += btnConfirmarPedido_Click;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(164, 344);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(150, 30);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "R$ 0,00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTexto.ForeColor = Color.FromArgb(26, 34, 56);
            lblTotalTexto.Location = new Point(20, 352);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(90, 15);
            lblTotalTexto.TabIndex = 4;
            lblTotalTexto.Text = "Total do Pedido";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(227, 229, 236);
            panel1.Location = new Point(20, 333);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 1);
            panel1.TabIndex = 3;
            // 
            // flwItemPedido
            // 
            flwItemPedido.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flwItemPedido.AutoScroll = true;
            flwItemPedido.Controls.Add(lblPedidoVazio);
            flwItemPedido.FlowDirection = FlowDirection.TopDown;
            flwItemPedido.Location = new Point(20, 56);
            flwItemPedido.Name = "flwItemPedido";
            flwItemPedido.Size = new Size(294, 265);
            flwItemPedido.TabIndex = 2;
            flwItemPedido.WrapContents = false;
            // 
            // lblPedidoVazio
            // 
            lblPedidoVazio.AutoSize = true;
            lblPedidoVazio.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPedidoVazio.ForeColor = Color.FromArgb(107, 116, 136);
            lblPedidoVazio.Location = new Point(3, 0);
            lblPedidoVazio.Name = "lblPedidoVazio";
            lblPedidoVazio.Size = new Size(274, 30);
            lblPedidoVazio.TabIndex = 0;
            lblPedidoVazio.Text = "Seu pedido ainda está vazio. Adicione um produto para começar.";
            lblPedidoVazio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQtdItens
            // 
            lblQtdItens.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblQtdItens.BackColor = Color.FromArgb(243, 244, 248);
            lblQtdItens.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQtdItens.ForeColor = Color.Black;
            lblQtdItens.Location = new Point(244, 18);
            lblQtdItens.Name = "lblQtdItens";
            lblQtdItens.Size = new Size(70, 22);
            lblQtdItens.TabIndex = 1;
            lblQtdItens.Text = "0 Itens";
            lblQtdItens.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPedidoTitulo
            // 
            lblPedidoTitulo.AutoSize = true;
            lblPedidoTitulo.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPedidoTitulo.ForeColor = Color.FromArgb(26, 34, 56);
            lblPedidoTitulo.Location = new Point(20, 16);
            lblPedidoTitulo.Name = "lblPedidoTitulo";
            lblPedidoTitulo.Size = new Size(101, 23);
            lblPedidoTitulo.TabIndex = 0;
            lblPedidoTitulo.Text = "Seu pedido";
            // 
            // frmBurgerByte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 597);
            Controls.Add(tlpPainelGeral);
            Controls.Add(pnl_Topo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBurgerByte";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Burger Point";
            Load += frmBurgerByte_Load;
            pnl_Topo.ResumeLayout(false);
            pnl_Topo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picIconForms).EndInit();
            tlpPainelGeral.ResumeLayout(false);
            pnl_Esquerda.ResumeLayout(false);
            pnl_Esquerda.PerformLayout();
            flpFiltros.ResumeLayout(false);
            pnl_Direita.ResumeLayout(false);
            pnl_Direita.PerformLayout();
            flwItemPedido.ResumeLayout(false);
            flwItemPedido.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_Topo;
        private Label lbl_Titulo;
        private Label lbl_Subtitulo;
        internal TableLayoutPanel tlpPainelGeral;
        private Panel pnl_Esquerda;
        private Panel pnl_Direita;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private FlowLayoutPanel flpFiltros;
        private FlowLayoutPanel flwProdutos;
        private Label lblPedidoTitulo;
        private Label lblQtdItens;
        private FlowLayoutPanel flwItemPedido;
        private Panel panel1;
        private Label lblTotalTexto;
        private Label lblTotal;
        private PictureBox picIconForms;
        private Label lblPedidoVazio;
        private back_BurgerByte.Controls.BotaoArredondado btnConfirmarPedido;
        private back_BurgerByte.Controls.BotaoArredondado btn_Todos;
        private back_BurgerByte.Controls.BotaoArredondado btn_Lanches;
        private back_BurgerByte.Controls.BotaoArredondado btn_Acompanhamentos;
        private back_BurgerByte.Controls.BotaoArredondado btn_Bebidas;
        private back_BurgerByte.Controls.BotaoArredondado btn_Sobremesas;
    }
}
