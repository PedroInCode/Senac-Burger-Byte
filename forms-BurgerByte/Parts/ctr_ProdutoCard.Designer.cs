namespace forms_BurgerByte.Parts
{
    partial class ctr_ProdutoCard
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            picProduto = new PictureBox();
            lblNome = new Label();
            lblDescricao = new Label();
            lblPreco = new Label();
            nudQuantidade = new NumericUpDown();
            btnAdicionar = new back_BurgerByte.Controls.BotaoArredondado();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // picProduto
            // 
            picProduto.BackColor = Color.FromArgb(241, 239, 232);
            picProduto.Location = new Point(0, 0);
            picProduto.Name = "picProduto";
            picProduto.Size = new Size(210, 100);
            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.TabIndex = 0;
            picProduto.TabStop = false;
            // 
            // lblNome
            // 
            lblNome.ForeColor = Color.FromArgb(26, 34, 56);
            lblNome.Location = new Point(12, 108);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(186, 22);
            lblNome.TabIndex = 1;
            lblNome.Text = "Produto";
            // 
            // lblDescricao
            // 
            lblDescricao.AutoEllipsis = true;
            lblDescricao.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescricao.ForeColor = Color.FromArgb(107, 116, 136);
            lblDescricao.Location = new Point(12, 132);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(186, 34);
            lblDescricao.TabIndex = 2;
            lblDescricao.Text = "Descricao";
            // 
            // lblPreco
            // 
            lblPreco.FlatStyle = FlatStyle.Flat;
            lblPreco.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.FromArgb(26, 34, 56);
            lblPreco.Location = new Point(8, 166);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(186, 26);
            lblPreco.TabIndex = 3;
            lblPreco.Text = "R$ 0,00";
            // 
            // nudQuantidade
            // 
            nudQuantidade.Location = new Point(12, 208);
            nudQuantidade.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(64, 23);
            nudQuantidade.TabIndex = 4;
            nudQuantidade.TextAlign = HorizontalAlignment.Center;
            nudQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAdicionar
            // 
            btnAdicionar.BackColor = Color.FromArgb(242, 181, 68);
            btnAdicionar.CorBorda = Color.FromArgb(227, 229, 236);
            btnAdicionar.EspessuraBorda = 1;
            btnAdicionar.FlatAppearance.BorderColor = Color.FromArgb(242, 181, 68);
            btnAdicionar.FlatAppearance.BorderSize = 0;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.ForeColor = Color.FromArgb(26, 34, 56);
            btnAdicionar.Location = new Point(95, 202);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Raio = 15;
            btnAdicionar.Size = new Size(96, 32);
            btnAdicionar.TabIndex = 5;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = false;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // ctr_ProdutoCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnAdicionar);
            Controls.Add(nudQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblDescricao);
            Controls.Add(lblNome);
            Controls.Add(picProduto);
            Margin = new Padding(4);
            Name = "ctr_ProdutoCard";
            Size = new Size(210, 245);
            Load += ctr_ProdutoCard_Load;
            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picProduto;
        private Label lblNome;
        private Label lblDescricao;
        private Label lblPreco;
        private NumericUpDown nudQuantidade;
        private back_BurgerByte.Controls.BotaoArredondado btnAdicionar;
    }
}
