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
            pnl_Topo = new Panel();
            lbl_Subtitulo = new Label();
            lbl_Titulo = new Label();
            pnl_Logo = new Panel();
            tlpPainelGeral = new TableLayoutPanel();
            pnl_Esquerda = new Panel();
            flwProdutos = new FlowLayoutPanel();
            flpFiltros = new FlowLayoutPanel();
            btnTodos = new back_BurgerByte.Controls.BotaoArredondado();
            btnLanches = new back_BurgerByte.Controls.BotaoArredondado();
            btnAcompanhamentos = new back_BurgerByte.Controls.BotaoArredondado();
            btnBebidas = new back_BurgerByte.Controls.BotaoArredondado();
            btnSobremesas = new back_BurgerByte.Controls.BotaoArredondado();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            pnl_Direita = new Panel();
            btnConfirmar = new back_BurgerByte.Controls.BotaoArredondado();
            lblTotal = new Label();
            lblTotalTexto = new Label();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblQtdItens = new Label();
            lblPedidoTitulo = new Label();
            pnl_Topo.SuspendLayout();
            tlpPainelGeral.SuspendLayout();
            pnl_Esquerda.SuspendLayout();
            flpFiltros.SuspendLayout();
            pnl_Direita.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_Topo
            // 
            pnl_Topo.BackColor = Color.FromArgb(26, 34, 56);
            pnl_Topo.Controls.Add(lbl_Subtitulo);
            pnl_Topo.Controls.Add(lbl_Titulo);
            pnl_Topo.Controls.Add(pnl_Logo);
            pnl_Topo.Dock = DockStyle.Top;
            pnl_Topo.Location = new Point(0, 0);
            pnl_Topo.Name = "pnl_Topo";
            pnl_Topo.Size = new Size(1068, 88);
            pnl_Topo.TabIndex = 0;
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
            // pnl_Logo
            // 
            pnl_Logo.BackColor = Color.FromArgb(242, 181, 68);
            pnl_Logo.Location = new Point(22, 22);
            pnl_Logo.Name = "pnl_Logo";
            pnl_Logo.Size = new Size(44, 44);
            pnl_Logo.TabIndex = 0;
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
            flpFiltros.Controls.Add(btnTodos);
            flpFiltros.Controls.Add(btnLanches);
            flpFiltros.Controls.Add(btnAcompanhamentos);
            flpFiltros.Controls.Add(btnBebidas);
            flpFiltros.Controls.Add(btnSobremesas);
            flpFiltros.Location = new Point(20, 78);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Size = new Size(682, 34);
            flpFiltros.TabIndex = 2;
            // 
            // btnTodos
            // 
            btnTodos.BackColor = Color.FromArgb(26, 34, 56);
            btnTodos.CorBorda = Color.FromArgb(227, 229, 236);
            btnTodos.Cursor = Cursors.Hand;
            btnTodos.EspessuraBorda = 1;
            btnTodos.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnTodos.FlatStyle = FlatStyle.Flat;
            btnTodos.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTodos.ForeColor = Color.White;
            btnTodos.Location = new Point(0, 0);
            btnTodos.Margin = new Padding(0, 0, 8, 0);
            btnTodos.Name = "btnTodos";
            btnTodos.Raio = 15;
            btnTodos.Size = new Size(60, 30);
            btnTodos.TabIndex = 0;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = false;
            // 
            // btnLanches
            // 
            btnLanches.BackColor = Color.White;
            btnLanches.CorBorda = Color.FromArgb(227, 229, 236);
            btnLanches.Cursor = Cursors.Hand;
            btnLanches.EspessuraBorda = 1;
            btnLanches.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnLanches.FlatStyle = FlatStyle.Flat;
            btnLanches.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLanches.ForeColor = Color.FromArgb(26, 34, 56);
            btnLanches.Location = new Point(68, 0);
            btnLanches.Margin = new Padding(0, 0, 8, 0);
            btnLanches.Name = "btnLanches";
            btnLanches.Raio = 15;
            btnLanches.Size = new Size(70, 30);
            btnLanches.TabIndex = 1;
            btnLanches.Text = "Lanches";
            btnLanches.UseVisualStyleBackColor = false;
            // 
            // btnAcompanhamentos
            // 
            btnAcompanhamentos.BackColor = Color.White;
            btnAcompanhamentos.CorBorda = Color.FromArgb(227, 229, 236);
            btnAcompanhamentos.Cursor = Cursors.Hand;
            btnAcompanhamentos.EspessuraBorda = 1;
            btnAcompanhamentos.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnAcompanhamentos.FlatStyle = FlatStyle.Flat;
            btnAcompanhamentos.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAcompanhamentos.ForeColor = Color.FromArgb(26, 34, 56);
            btnAcompanhamentos.Location = new Point(146, 0);
            btnAcompanhamentos.Margin = new Padding(0, 0, 8, 0);
            btnAcompanhamentos.Name = "btnAcompanhamentos";
            btnAcompanhamentos.Raio = 15;
            btnAcompanhamentos.Size = new Size(130, 30);
            btnAcompanhamentos.TabIndex = 2;
            btnAcompanhamentos.Text = "Acompanhamentos";
            btnAcompanhamentos.UseVisualStyleBackColor = false;
            // 
            // btnBebidas
            // 
            btnBebidas.BackColor = Color.White;
            btnBebidas.CorBorda = Color.FromArgb(227, 229, 236);
            btnBebidas.Cursor = Cursors.Hand;
            btnBebidas.EspessuraBorda = 1;
            btnBebidas.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnBebidas.FlatStyle = FlatStyle.Flat;
            btnBebidas.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBebidas.ForeColor = Color.FromArgb(26, 34, 56);
            btnBebidas.Location = new Point(284, 0);
            btnBebidas.Margin = new Padding(0, 0, 8, 0);
            btnBebidas.Name = "btnBebidas";
            btnBebidas.Raio = 15;
            btnBebidas.Size = new Size(75, 30);
            btnBebidas.TabIndex = 4;
            btnBebidas.Text = "Bebidas";
            btnBebidas.UseVisualStyleBackColor = false;
            // 
            // btnSobremesas
            // 
            btnSobremesas.BackColor = Color.White;
            btnSobremesas.CorBorda = Color.FromArgb(227, 229, 236);
            btnSobremesas.Cursor = Cursors.Hand;
            btnSobremesas.EspessuraBorda = 1;
            btnSobremesas.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnSobremesas.FlatStyle = FlatStyle.Flat;
            btnSobremesas.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSobremesas.ForeColor = Color.FromArgb(26, 34, 56);
            btnSobremesas.Location = new Point(367, 0);
            btnSobremesas.Margin = new Padding(0, 0, 8, 0);
            btnSobremesas.Name = "btnSobremesas";
            btnSobremesas.Raio = 15;
            btnSobremesas.Size = new Size(95, 30);
            btnSobremesas.TabIndex = 5;
            btnSobremesas.Text = "Sobremesas";
            btnSobremesas.UseVisualStyleBackColor = false;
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
            pnl_Direita.Controls.Add(btnConfirmar);
            pnl_Direita.Controls.Add(lblTotal);
            pnl_Direita.Controls.Add(lblTotalTexto);
            pnl_Direita.Controls.Add(panel1);
            pnl_Direita.Controls.Add(flowLayoutPanel1);
            pnl_Direita.Controls.Add(lblQtdItens);
            pnl_Direita.Controls.Add(lblPedidoTitulo);
            pnl_Direita.Location = new Point(731, 3);
            pnl_Direita.Name = "pnl_Direita";
            pnl_Direita.Size = new Size(334, 503);
            pnl_Direita.TabIndex = 1;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnConfirmar.BackColor = Color.FromArgb(186, 192, 204);
            btnConfirmar.CorBorda = Color.FromArgb(227, 229, 236);
            btnConfirmar.EspessuraBorda = 1;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(20, 386);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Raio = 15;
            btnConfirmar.Size = new Size(294, 46);
            btnConfirmar.TabIndex = 6;
            btnConfirmar.Text = "Confirmar pedido";
            btnConfirmar.UseVisualStyleBackColor = false;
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
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(20, 56);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(294, 265);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.WrapContents = false;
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
            Name = "frmBurgerByte";
            Text = "frmBurgerByte";
            Load += this.frmBurgerByte_Load;
            pnl_Topo.ResumeLayout(false);
            pnl_Topo.PerformLayout();
            tlpPainelGeral.ResumeLayout(false);
            pnl_Esquerda.ResumeLayout(false);
            pnl_Esquerda.PerformLayout();
            flpFiltros.ResumeLayout(false);
            pnl_Direita.ResumeLayout(false);
            pnl_Direita.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_Topo;
        private Panel pnl_Logo;
        private Label lbl_Titulo;
        private Label lbl_Subtitulo;
        internal TableLayoutPanel tlpPainelGeral;
        private Panel pnl_Esquerda;
        private Panel pnl_Direita;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private FlowLayoutPanel flpFiltros;
        private FlowLayoutPanel flwProdutos;
        private back_BurgerByte.Controls.BotaoArredondado btnTodos;
        private back_BurgerByte.Controls.BotaoArredondado btnLanches;
        private back_BurgerByte.Controls.BotaoArredondado btnAcompanhamentos;
        private back_BurgerByte.Controls.BotaoArredondado btnBebidas;
        private back_BurgerByte.Controls.BotaoArredondado btnSobremesas;
        private Label lblPedidoTitulo;
        private Label lblQtdItens;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private Label lblTotalTexto;
        private Label lblTotal;
        private back_BurgerByte.Controls.BotaoArredondado btnConfirmar;
    }
}
