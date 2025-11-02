namespace Trabalho
{
    partial class EditarProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblTitulo = new Label();
            lblEstoqueMinimo = new Label();
            lblMensagem = new Label();
            lblCampos = new Label();
            txtEstoqueMinimo = new TextBox();
            txtPreco = new TextBox();
            cmbAtivo = new CheckBox();
            lblEstado = new Label();
            txtQuantidade = new TextBox();
            lblQuantidade = new Label();
            btnNovaCategoria = new Button();
            btnSalvar = new Button();
            txtNome = new TextBox();
            cmbCategoria = new ComboBox();
            lblEstoque = new Label();
            lblCategoria = new Label();
            lblPreco = new Label();
            lblNome = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblTitulo);
            panel1.Controls.Add(lblEstoqueMinimo);
            panel1.Controls.Add(lblMensagem);
            panel1.Controls.Add(lblCampos);
            panel1.Controls.Add(txtEstoqueMinimo);
            panel1.Controls.Add(txtPreco);
            panel1.Controls.Add(cmbAtivo);
            panel1.Controls.Add(lblEstado);
            panel1.Controls.Add(txtQuantidade);
            panel1.Controls.Add(lblQuantidade);
            panel1.Controls.Add(btnNovaCategoria);
            panel1.Controls.Add(btnSalvar);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(cmbCategoria);
            panel1.Controls.Add(lblEstoque);
            panel1.Controls.Add(lblCategoria);
            panel1.Controls.Add(lblPreco);
            panel1.Controls.Add(lblNome);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(420, 413);
            panel1.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial Rounded MT Bold", 21F);
            lblTitulo.ForeColor = SystemColors.Highlight;
            lblTitulo.Location = new Point(100, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(263, 40);
            lblTitulo.TabIndex = 37;
            lblTitulo.Text = "Editar Produto";
            // 
            // lblEstoqueMinimo
            // 
            lblEstoqueMinimo.AutoSize = true;
            lblEstoqueMinimo.BackColor = Color.White;
            lblEstoqueMinimo.Font = new Font("Segoe UI", 7F);
            lblEstoqueMinimo.ForeColor = Color.Red;
            lblEstoqueMinimo.Location = new Point(63, 265);
            lblEstoqueMinimo.Name = "lblEstoqueMinimo";
            lblEstoqueMinimo.Size = new Size(300, 15);
            lblEstoqueMinimo.TabIndex = 36;
            lblEstoqueMinimo.Text = "Quantidade não pode ser maior que o estoque mínimo.";
            lblEstoqueMinimo.Visible = false;
            // 
            // lblMensagem
            // 
            lblMensagem.AutoSize = true;
            lblMensagem.BackColor = Color.MidnightBlue;
            lblMensagem.ForeColor = Color.DeepSkyBlue;
            lblMensagem.Location = new Point(161, 318);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(104, 20);
            lblMensagem.TabIndex = 35;
            lblMensagem.Text = "Produto salvo!";
            lblMensagem.Visible = false;
            // 
            // lblCampos
            // 
            lblCampos.AutoSize = true;
            lblCampos.Font = new Font("Segoe UI", 7F);
            lblCampos.ForeColor = Color.Red;
            lblCampos.Location = new Point(173, 265);
            lblCampos.Name = "lblCampos";
            lblCampos.Size = new Size(190, 15);
            lblCampos.TabIndex = 34;
            lblCampos.Text = "Todos os campos são obrigatórios.";
            lblCampos.Visible = false;
            // 
            // txtEstoqueMinimo
            // 
            txtEstoqueMinimo.Location = new Point(173, 161);
            txtEstoqueMinimo.Name = "txtEstoqueMinimo";
            txtEstoqueMinimo.Size = new Size(190, 27);
            txtEstoqueMinimo.TabIndex = 33;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(100, 128);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(263, 27);
            txtPreco.TabIndex = 32;
            // 
            // cmbAtivo
            // 
            cmbAtivo.AutoSize = true;
            cmbAtivo.Location = new Point(108, 277);
            cmbAtivo.Name = "cmbAtivo";
            cmbAtivo.Size = new Size(66, 24);
            cmbAtivo.TabIndex = 31;
            cmbAtivo.Text = "Ativo";
            cmbAtivo.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(46, 280);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(63, 17);
            lblEstado.TabIndex = 30;
            lblEstado.Text = "Estado:";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(152, 235);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(102, 27);
            txtQuantidade.TabIndex = 29;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantidade.Location = new Point(46, 240);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(97, 17);
            lblQuantidade.TabIndex = 28;
            lblQuantidade.Text = "Quantidade:";
            // 
            // btnNovaCategoria
            // 
            btnNovaCategoria.Font = new Font("Segoe UI", 7F);
            btnNovaCategoria.Location = new Point(260, 236);
            btnNovaCategoria.Name = "btnNovaCategoria";
            btnNovaCategoria.Size = new Size(103, 26);
            btnNovaCategoria.TabIndex = 27;
            btnNovaCategoria.Text = "Nova Categoria";
            btnNovaCategoria.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(104, 341);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(223, 51);
            btnSalvar.TabIndex = 26;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(100, 95);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(263, 27);
            txtNome.TabIndex = 25;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(131, 197);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(232, 28);
            cmbCategoria.TabIndex = 24;
            // 
            // lblEstoque
            // 
            lblEstoque.AutoSize = true;
            lblEstoque.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstoque.Location = new Point(46, 164);
            lblEstoque.Name = "lblEstoque";
            lblEstoque.Size = new Size(124, 20);
            lblEstoque.TabIndex = 23;
            lblEstoque.Text = "Estoque Mínimo:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.Location = new Point(46, 200);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(79, 20);
            lblCategoria.TabIndex = 22;
            lblCategoria.Text = "Categoria:";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.Location = new Point(46, 131);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(52, 20);
            lblPreco.TabIndex = 21;
            lblPreco.Text = "Preço:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(46, 95);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 20);
            lblNome.TabIndex = 20;
            lblNome.Text = "Nome:";
            // 
            // EditarProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 437);
            Controls.Add(panel1);
            Name = "EditarProduto";
            Text = "EditarProduto";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitulo;
        private Label lblEstoqueMinimo;
        private Label lblMensagem;
        private Label lblCampos;
        private TextBox txtEstoqueMinimo;
        private TextBox txtPreco;
        private CheckBox cmbAtivo;
        private Label lblEstado;
        private TextBox txtQuantidade;
        private Label lblQuantidade;
        private Button btnNovaCategoria;
        private Button btnSalvar;
        private TextBox txtNome;
        private ComboBox cmbCategoria;
        private Label lblEstoque;
        private Label lblCategoria;
        private Label lblPreco;
        private Label lblNome;
    }
}