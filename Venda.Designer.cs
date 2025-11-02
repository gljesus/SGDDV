namespace Trabalho
{
    partial class Venda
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
            btnRemoverItem = new Button();
            lblCategoria = new Label();
            lblDesconto = new Label();
            lblQuantidade = new Label();
            numDesconto = new NumericUpDown();
            numQuantidade = new NumericUpDown();
            cboCategoria = new ComboBox();
            lstPesquisar = new ListBox();
            txtPesquisar = new TextBox();
            btnFinalizarVenda = new Button();
            btnAdicionar = new Button();
            lsvProdutos = new ListView();
            pnlTotal = new Panel();
            lblPreco = new Label();
            lblTotal = new Label();
            lblTotalText = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDesconto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            pnlTotal.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnRemoverItem);
            panel1.Controls.Add(lblCategoria);
            panel1.Controls.Add(lblDesconto);
            panel1.Controls.Add(lblQuantidade);
            panel1.Controls.Add(numDesconto);
            panel1.Controls.Add(numQuantidade);
            panel1.Controls.Add(cboCategoria);
            panel1.Controls.Add(lstPesquisar);
            panel1.Controls.Add(txtPesquisar);
            panel1.Controls.Add(btnFinalizarVenda);
            panel1.Controls.Add(btnAdicionar);
            panel1.Controls.Add(lsvProdutos);
            panel1.Controls.Add(pnlTotal);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1177, 485);
            panel1.TabIndex = 0;
            // 
            // btnRemoverItem
            // 
            btnRemoverItem.BackColor = Color.Red;
            btnRemoverItem.Font = new Font("Arial Rounded MT Bold", 9F);
            btnRemoverItem.Location = new Point(276, 395);
            btnRemoverItem.Name = "btnRemoverItem";
            btnRemoverItem.Size = new Size(121, 26);
            btnRemoverItem.TabIndex = 33;
            btnRemoverItem.Text = "Remover Item";
            btnRemoverItem.UseVisualStyleBackColor = false;
            btnRemoverItem.Click += btnRemoverItem_Click;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategoria.Location = new Point(18, 37);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(172, 17);
            lblCategoria.TabIndex = 32;
            lblCategoria.Text = "Selecione a categoria:";
            // 
            // lblDesconto
            // 
            lblDesconto.AutoSize = true;
            lblDesconto.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDesconto.Location = new Point(18, 282);
            lblDesconto.Name = "lblDesconto";
            lblDesconto.Size = new Size(82, 17);
            lblDesconto.TabIndex = 31;
            lblDesconto.Text = "Desconto:";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantidade.Location = new Point(17, 253);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(97, 17);
            lblQuantidade.TabIndex = 30;
            lblQuantidade.Text = "Quantidade:";
            // 
            // numDesconto
            // 
            numDesconto.Location = new Point(121, 282);
            numDesconto.Margin = new Padding(4);
            numDesconto.Name = "numDesconto";
            numDesconto.Size = new Size(85, 27);
            numDesconto.TabIndex = 29;
            numDesconto.ValueChanged += numDesconto_ValueChanged_1;
            numDesconto.KeyUp += numDesconto_KeyUp;
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(121, 249);
            numQuantidade.Margin = new Padding(4);
            numQuantidade.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(85, 27);
            numQuantidade.TabIndex = 28;
            numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantidade.ValueChanged += numQuantidade_ValueChanged;
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(17, 58);
            cboCategoria.Margin = new Padding(4);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(245, 28);
            cboCategoria.TabIndex = 27;
            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            // 
            // lstPesquisar
            // 
            lstPesquisar.FormattingEnabled = true;
            lstPesquisar.Location = new Point(18, 131);
            lstPesquisar.Margin = new Padding(4);
            lstPesquisar.Name = "lstPesquisar";
            lstPesquisar.Size = new Size(245, 104);
            lstPesquisar.TabIndex = 26;
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(18, 96);
            txtPesquisar.Margin = new Padding(4);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(245, 27);
            txtPesquisar.TabIndex = 25;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            // 
            // btnFinalizarVenda
            // 
            btnFinalizarVenda.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnFinalizarVenda.AutoSize = true;
            btnFinalizarVenda.BackColor = SystemColors.HotTrack;
            btnFinalizarVenda.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFinalizarVenda.Location = new Point(1027, 428);
            btnFinalizarVenda.Margin = new Padding(4);
            btnFinalizarVenda.Name = "btnFinalizarVenda";
            btnFinalizarVenda.Size = new Size(136, 44);
            btnFinalizarVenda.TabIndex = 24;
            btnFinalizarVenda.Text = "Finalizar";
            btnFinalizarVenda.UseVisualStyleBackColor = false;
            btnFinalizarVenda.Click += btnFinalizarVenda_Click;
            // 
            // btnAdicionar
            // 
            btnAdicionar.AutoSize = true;
            btnAdicionar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdicionar.Location = new Point(17, 342);
            btnAdicionar.Margin = new Padding(4);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(246, 38);
            btnAdicionar.TabIndex = 23;
            btnAdicionar.Text = "Adicionar item";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            btnAdicionar.KeyUp += btnAdicionar_KeyUp;
            // 
            // lsvProdutos
            // 
            lsvProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lsvProdutos.BorderStyle = BorderStyle.FixedSingle;
            lsvProdutos.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lsvProdutos.HideSelection = true;
            lsvProdutos.Location = new Point(276, 17);
            lsvProdutos.Margin = new Padding(4);
            lsvProdutos.Name = "lsvProdutos";
            lsvProdutos.Size = new Size(887, 317);
            lsvProdutos.TabIndex = 22;
            lsvProdutos.UseCompatibleStateImageBehavior = false;
            lsvProdutos.ColumnWidthChanging += lsvProdutos_ColumnWidthChanging;
            lsvProdutos.SelectedIndexChanged += lsvProdutos_SelectedIndexChanged;
            // 
            // pnlTotal
            // 
            pnlTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTotal.BackColor = SystemColors.Highlight;
            pnlTotal.Controls.Add(lblPreco);
            pnlTotal.Controls.Add(lblTotal);
            pnlTotal.Controls.Add(lblTotalText);
            pnlTotal.Location = new Point(276, 342);
            pnlTotal.Margin = new Padding(4);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Size = new Size(887, 46);
            pnlTotal.TabIndex = 21;
            // 
            // lblPreco
            // 
            lblPreco.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblPreco.BackColor = SystemColors.Highlight;
            lblPreco.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = SystemColors.Control;
            lblPreco.Location = new Point(674, 5);
            lblPreco.Margin = new Padding(4, 0, 4, 0);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(209, 35);
            lblPreco.TabIndex = 30;
            lblPreco.Text = "00,00";
            lblPreco.TextAlign = ContentAlignment.TopRight;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = SystemColors.Control;
            lblTotal.Location = new Point(961, -49);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(209, 35);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "00,00";
            lblTotal.TextAlign = ContentAlignment.TopRight;
            // 
            // lblTotalText
            // 
            lblTotalText.AutoSize = true;
            lblTotalText.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalText.ForeColor = SystemColors.Control;
            lblTotalText.Location = new Point(0, 0);
            lblTotalText.Margin = new Padding(4, 0, 4, 0);
            lblTotalText.Name = "lblTotalText";
            lblTotalText.Size = new Size(215, 35);
            lblTotalText.TabIndex = 1;
            lblTotalText.Text = "Total da Compra:";
            // 
            // Venda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1198, 517);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Venda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Venda";
            SizeChanged += Venda_SizeChanged;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDesconto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            pnlTotal.ResumeLayout(false);
            pnlTotal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnRemoverItem;
        private Label lblCategoria;
        private Label lblDesconto;
        private Label lblQuantidade;
        private NumericUpDown numDesconto;
        private NumericUpDown numQuantidade;
        private ComboBox cboCategoria;
        private ListBox lstPesquisar;
        private TextBox txtPesquisar;
        private Button btnFinalizarVenda;
        private Button btnAdicionar;
        private ListView lsvProdutos;
        private Panel pnlTotal;
        private Label lblPreco;
        private Label lblTotal;
        private Label lblTotalText;
    }
}