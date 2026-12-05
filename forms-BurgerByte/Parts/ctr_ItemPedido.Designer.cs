namespace forms_BurgerByte.Parts
{
    partial class ctr_ItemPedido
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
            lblNome = new Label();
            lblSubtotal = new Label();
            lblDetalhe = new Label();
            btnMenos = new back_BurgerByte.Controls.BotaoArredondado();
            btnMais = new back_BurgerByte.Controls.BotaoArredondado();
            btnRemover = new back_BurgerByte.Controls.BotaoArredondado();
            flowLayoutPanel1 = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoEllipsis = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.ForeColor = Color.FromArgb(26, 34, 56);
            lblNome.Location = new Point(0, 4);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(190, 20);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome Produto";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.ForeColor = Color.FromArgb(26, 34, 56);
            lblSubtotal.Location = new Point(190, 4);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(82, 20);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "label1";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetalhe
            // 
            lblDetalhe.ForeColor = Color.FromArgb(107, 116, 136);
            lblDetalhe.Location = new Point(0, 26);
            lblDetalhe.Name = "lblDetalhe";
            lblDetalhe.Size = new Size(272, 18);
            lblDetalhe.TabIndex = 2;
            lblDetalhe.Text = "1 × R$ 24,90";
            // 
            // btnMenos
            // 
            btnMenos.BackColor = Color.White;
            btnMenos.CorBorda = Color.FromArgb(227, 229, 236);
            btnMenos.EspessuraBorda = 1;
            btnMenos.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnMenos.FlatAppearance.BorderSize = 0;
            btnMenos.FlatStyle = FlatStyle.Flat;
            btnMenos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenos.Location = new Point(0, 50);
            btnMenos.Name = "btnMenos";
            btnMenos.Raio = 15;
            btnMenos.Size = new Size(28, 24);
            btnMenos.TabIndex = 3;
            btnMenos.Text = "–";
            btnMenos.UseVisualStyleBackColor = false;
            btnMenos.Click += btnMenos_Click;
            // 
            // btnMais
            // 
            btnMais.BackColor = Color.White;
            btnMais.CorBorda = Color.FromArgb(227, 229, 236);
            btnMais.EspessuraBorda = 1;
            btnMais.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnMais.FlatAppearance.BorderSize = 0;
            btnMais.FlatStyle = FlatStyle.Flat;
            btnMais.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMais.Location = new Point(34, 50);
            btnMais.Name = "btnMais";
            btnMais.Raio = 15;
            btnMais.Size = new Size(28, 24);
            btnMais.TabIndex = 4;
            btnMais.Text = "+";
            btnMais.UseVisualStyleBackColor = false;
            btnMais.Click += btnMais_Click;
            // 
            // btnRemover
            // 
            btnRemover.BackColor = Color.White;
            btnRemover.CorBorda = Color.FromArgb(227, 229, 236);
            btnRemover.EspessuraBorda = 1;
            btnRemover.FlatAppearance.BorderColor = Color.FromArgb(227, 229, 236);
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemover.Location = new Point(68, 50);
            btnRemover.Name = "btnRemover";
            btnRemover.Raio = 15;
            btnRemover.Size = new Size(28, 24);
            btnRemover.TabIndex = 5;
            btnRemover.Text = "×";
            btnRemover.UseVisualStyleBackColor = false;
            btnRemover.Click += btnRemover_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(227, 229, 236);
            flowLayoutPanel1.Location = new Point(0, 86);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(272, 1);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // ctr_ItemPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btnRemover);
            Controls.Add(btnMais);
            Controls.Add(btnMenos);
            Controls.Add(lblDetalhe);
            Controls.Add(lblSubtotal);
            Controls.Add(lblNome);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Margin = new Padding(0);
            Name = "ctr_ItemPedido";
            Size = new Size(272, 88);
            Load += ctr_ItemPedido_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label lblNome;
        private Label lblSubtotal;
        private Label lblDetalhe;
        private back_BurgerByte.Controls.BotaoArredondado btnMenos;
        private back_BurgerByte.Controls.BotaoArredondado btnMais;
        private back_BurgerByte.Controls.BotaoArredondado btnRemover;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
