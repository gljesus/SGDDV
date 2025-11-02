namespace Trabalho
{
    partial class CadastroProduto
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
            lblAlertaProduto = new Label();
            lblEstoqueMinimo = new Label();
            lblSalvo = new Label();
            lblCampos = new Label();
            txtEstoque = new TextBox();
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
            label1 = new Label();
            btnListaProduto = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(btnListaProduto);
            panel1.Controls.Add(lblAlertaProduto);
            panel1.Controls.Add(lblEstoqueMinimo);
            panel1.Controls.Add(lblSalvo);
            panel1.Controls.Add(lblCampos);
            panel1.Controls.Add(txtEstoque);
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
            panel1.Controls.Add(label1);
            panel1.Location = new Point(11, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(367, 477);
            panel1.TabIndex = 0;
            // 
            // lblAlertaProduto
            // 
            lblAlertaProduto.AutoSize = true;
            lblAlertaProduto.BackColor = Color.White;
            lblAlertaProduto.Font = new Font("Segoe UI", 7F);
            lblAlertaProduto.ForeColor = Color.Red;
            lblAlertaProduto.Location = new Point(219, 335);
            lblAlertaProduto.Name = "lblAlertaProduto";
            lblAlertaProduto.Size = new Size(38, 15);
            lblAlertaProduto.TabIndex = 20;
            lblAlertaProduto.Text = "label2";
            lblAlertaProduto.Visible = false;
            // 
            // lblEstoqueMinimo
            // 
            lblEstoqueMinimo.AutoSize = true;
            lblEstoqueMinimo.BackColor = Color.White;
            lblEstoqueMinimo.Font = new Font("Segoe UI", 7F);
            lblEstoqueMinimo.ForeColor = Color.Red;
            lblEstoqueMinimo.Location = new Point(94, 335);
            lblEstoqueMinimo.Name = "lblEstoqueMinimo";
            lblEstoqueMinimo.Size = new Size(255, 15);
            lblEstoqueMinimo.TabIndex = 19;
            lblEstoqueMinimo.Text = "Quantidade nao pode ser maior que o estoque.";
            lblEstoqueMinimo.Visible = false;
            // 
            // lblSalvo
            // 
            lblSalvo.AutoSize = true;
            lblSalvo.BackColor = Color.MidnightBlue;
            lblSalvo.ForeColor = Color.DeepSkyBlue;
            lblSalvo.Location = new Point(147, 377);
            lblSalvo.Name = "lblSalvo";
            lblSalvo.Size = new Size(104, 20);
            lblSalvo.TabIndex = 18;
            lblSalvo.Text = "Produto salvo!";
            lblSalvo.Visible = false;
            // 
            // lblCampos
            // 
            lblCampos.AutoSize = true;
            lblCampos.Font = new Font("Segoe UI", 7F);
            lblCampos.ForeColor = Color.Red;
            lblCampos.Location = new Point(234, 335);
            lblCampos.Name = "lblCampos";
            lblCampos.Size = new Size(38, 15);
            lblCampos.TabIndex = 17;
            lblCampos.Text = "label2";
            lblCampos.Visible = false;
            // 
            // txtEstoque
            // 
            txtEstoque.Location = new Point(147, 227);
            txtEstoque.Name = "txtEstoque";
            txtEstoque.Size = new Size(189, 27);
            txtEstoque.TabIndex = 16;
            txtEstoque.TextChanged += LimparErro_TextChanged;
            txtEstoque.KeyPress += ApenasNumeros_KeyPress;
            txtEstoque.KeyUp += txtEstoque_KeyUp;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(90, 195);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(247, 27);
            txtPreco.TabIndex = 15;
            txtPreco.TextChanged += LimparErro_TextChanged;
            txtPreco.KeyPress += ApenasNumeros_KeyPress;
            txtPreco.KeyUp += txtPreco_KeyUp;
            // 
            // cmbAtivo
            // 
            cmbAtivo.AutoSize = true;
            cmbAtivo.Location = new Point(102, 349);
            cmbAtivo.Name = "cmbAtivo";
            cmbAtivo.Size = new Size(66, 24);
            cmbAtivo.TabIndex = 14;
            cmbAtivo.Text = "Ativo";
            cmbAtivo.UseVisualStyleBackColor = true;
            cmbAtivo.CheckedChanged += chbAtivo_CheckedChanged;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(32, 353);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(59, 18);
            lblEstado.TabIndex = 13;
            lblEstado.Text = "Estado:";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(123, 301);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(106, 27);
            txtQuantidade.TabIndex = 12;
            txtQuantidade.TextChanged += LimparErro_TextChanged;
            txtQuantidade.KeyPress += ApenasNumeros_KeyPress;
            txtQuantidade.KeyUp += txtQuantidade_KeyUp;
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantidade.Location = new Point(32, 307);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(87, 18);
            lblQuantidade.TabIndex = 11;
            lblQuantidade.Text = "Quantidade:";
            // 
            // btnNovaCategoria
            // 
            btnNovaCategoria.Font = new Font("Segoe UI", 7F);
            btnNovaCategoria.Location = new Point(234, 301);
            btnNovaCategoria.Name = "btnNovaCategoria";
            btnNovaCategoria.Size = new Size(103, 27);
            btnNovaCategoria.TabIndex = 10;
            btnNovaCategoria.Text = "Nova Categoria";
            btnNovaCategoria.UseVisualStyleBackColor = true;
            btnNovaCategoria.Click += btnNovaCategoria_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(79, 407);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(223, 51);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(90, 161);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(247, 27);
            txtNome.TabIndex = 8;
            txtNome.TextChanged += LimparErro_TextChanged;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(105, 263);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(233, 28);
            cmbCategoria.TabIndex = 7;
            cmbCategoria.TextChanged += LimparErro_TextChanged;
            cmbCategoria.KeyUp += cmbCategoria_KeyUp;
            // 
            // lblEstoque
            // 
            lblEstoque.AutoSize = true;
            lblEstoque.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstoque.Location = new Point(32, 229);
            lblEstoque.Name = "lblEstoque";
            lblEstoque.Size = new Size(124, 20);
            lblEstoque.TabIndex = 4;
            lblEstoque.Text = "Estoque Mínimo:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.Location = new Point(32, 267);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(79, 20);
            lblCategoria.TabIndex = 3;
            lblCategoria.Text = "Categoria:";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.Location = new Point(32, 197);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(52, 20);
            lblPreco.TabIndex = 2;
            lblPreco.Text = "Preço:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(32, 164);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 20);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 17F);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(54, 52);
            label1.Name = "label1";
            label1.Size = new Size(282, 33);
            label1.TabIndex = 0;
            label1.Text = "Cadastro de Produto";
            // 
            // btnListaProduto
            // 
            btnListaProduto.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnListaProduto.Location = new Point(102, 100);
            btnListaProduto.Name = "btnListaProduto";
            btnListaProduto.Size = new Size(169, 29);
            btnListaProduto.TabIndex = 23;
            btnListaProduto.Text = "Lista de produtos";
            btnListaProduto.UseVisualStyleBackColor = true;
            btnListaProduto.Click += btnListaProduto_Click;
            // 
            // CadastroProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(391, 501);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "CadastroProduto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CadastroProduto";
            Load += CadastroProduto_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnSalvar;
        private TextBox txtNome;
        private ComboBox cmbCategoria;
        private Label lblEstoque;
        private Label lblCategoria;
        private Label lblPreco;
        private Label lblNome;
        private Label label1;
        private Button btnNovaCategoria;
        private Label lblQuantidade;
        private Label lblEstado;
        private TextBox txtQuantidade;
        private TextBox txtEstoque;
        private TextBox txtPreco;
        private CheckBox cmbAtivo;
        private Label lblCampos;
        private Label lblSalvo;
        private Label lblEstoqueMinimo;
        private Label lblAlertaProduto;
        private Button btnListaProduto;
    }
}