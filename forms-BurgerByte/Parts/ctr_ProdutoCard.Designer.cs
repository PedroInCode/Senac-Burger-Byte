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
            pictureBox1 = new PictureBox();
            lblNome = new Label();
            lblDescricao = new Label();
            lblPreco = new Label();
            nudQuantidade = new NumericUpDown();
            botaoArredondado1 = new back_BurgerByte.Controls.BotaoArredondado();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(241, 239, 232);
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(210, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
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
            // botaoArredondado1
            // 
            botaoArredondado1.BackColor = Color.FromArgb(242, 181, 68);
            botaoArredondado1.CorBorda = Color.FromArgb(227, 229, 236);
            botaoArredondado1.EspessuraBorda = 1;
            botaoArredondado1.FlatAppearance.BorderColor = Color.FromArgb(242, 181, 68);
            botaoArredondado1.FlatAppearance.BorderSize = 0;
            botaoArredondado1.FlatStyle = FlatStyle.Flat;
            botaoArredondado1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            botaoArredondado1.ForeColor = Color.FromArgb(26, 34, 56);
            botaoArredondado1.Location = new Point(95, 202);
            botaoArredondado1.Name = "botaoArredondado1";
            botaoArredondado1.Raio = 15;
            botaoArredondado1.Size = new Size(96, 32);
            botaoArredondado1.TabIndex = 5;
            botaoArredondado1.Text = "Adicionar";
            botaoArredondado1.UseVisualStyleBackColor = false;
            // 
            // ctr_ProdutoCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(botaoArredondado1);
            Controls.Add(nudQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblDescricao);
            Controls.Add(lblNome);
            Controls.Add(pictureBox1);
            Margin = new Padding(4);
            Name = "ctr_ProdutoCard";
            Size = new Size(210, 245);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblNome;
        private Label lblDescricao;
        private Label lblPreco;
        private NumericUpDown nudQuantidade;
        private back_BurgerByte.Controls.BotaoArredondado botaoArredondado1;
    }
}
