namespace Trabalho
{
    partial class PagamentoVenda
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
            label1 = new Label();
            lblPD = new Label();
            lblFP = new Label();
            lblTotal = new Label();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            dgvParcelas = new DataGridView();
            lblQtdParcelas = new Label();
            numParcelas = new NumericUpDown();
            cboFormaPagamento = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParcelas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numParcelas).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblPD);
            panel1.Controls.Add(lblFP);
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(btnConfirmar);
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(dgvParcelas);
            panel1.Controls.Add(lblQtdParcelas);
            panel1.Controls.Add(numParcelas);
            panel1.Controls.Add(cboFormaPagamento);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(486, 475);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 30F);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(97, 33);
            label1.Name = "label1";
            label1.Size = new Size(301, 58);
            label1.TabIndex = 49;
            label1.Text = "Pagamento";
            // 
            // lblPD
            // 
            lblPD.AutoSize = true;
            lblPD.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPD.Location = new Point(165, 16);
            lblPD.Name = "lblPD";
            lblPD.Size = new Size(271, 17);
            lblPD.TabIndex = 48;
            lblPD.Text = "Em quantas parcelas deseja dividir?";
            lblPD.Visible = false;
            // 
            // lblFP
            // 
            lblFP.AutoSize = true;
            lblFP.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFP.Location = new Point(54, 111);
            lblFP.Name = "lblFP";
            lblFP.Size = new Size(252, 17);
            lblFP.TabIndex = 47;
            lblFP.Text = "Selecione a forma de pagamento:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(386, 163);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(50, 20);
            lblTotal.TabIndex = 46;
            lblTotal.Text = "label1";
            lblTotal.Visible = false;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.Lime;
            btnConfirmar.Location = new Point(331, 400);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(105, 39);
            btnConfirmar.TabIndex = 45;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Location = new Point(48, 400);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(105, 39);
            btnCancelar.TabIndex = 44;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // dgvParcelas
            // 
            dgvParcelas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParcelas.Location = new Point(48, 262);
            dgvParcelas.Name = "dgvParcelas";
            dgvParcelas.RowHeadersWidth = 51;
            dgvParcelas.Size = new Size(388, 116);
            dgvParcelas.TabIndex = 43;
            dgvParcelas.Visible = false;
            // 
            // lblQtdParcelas
            // 
            lblQtdParcelas.AutoSize = true;
            lblQtdParcelas.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQtdParcelas.Location = new Point(54, 189);
            lblQtdParcelas.Name = "lblQtdParcelas";
            lblQtdParcelas.Size = new Size(271, 17);
            lblQtdParcelas.TabIndex = 42;
            lblQtdParcelas.Text = "Em quantas parcelas deseja dividir?";
            lblQtdParcelas.Visible = false;
            // 
            // numParcelas
            // 
            numParcelas.Location = new Point(54, 209);
            numParcelas.Name = "numParcelas";
            numParcelas.Size = new Size(150, 27);
            numParcelas.TabIndex = 41;
            numParcelas.Visible = false;
            // 
            // cboFormaPagamento
            // 
            cboFormaPagamento.FormattingEnabled = true;
            cboFormaPagamento.Items.AddRange(new object[] { "Dinheiro", "Cartão de Crédito", "Cartão de Débito" });
            cboFormaPagamento.Location = new Point(54, 131);
            cboFormaPagamento.Name = "cboFormaPagamento";
            cboFormaPagamento.Size = new Size(194, 28);
            cboFormaPagamento.TabIndex = 40;
            cboFormaPagamento.SelectedIndexChanged += cboFormaPagamento_SelectedIndexChanged;
            // 
            // PagamentoVenda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(513, 507);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "PagamentoVenda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PagamentoVenda";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParcelas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numParcelas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTotal;
        private Button btnConfirmar;
        private Button btnCancelar;
        private DataGridView dgvParcelas;
        private Label lblQtdParcelas;
        private NumericUpDown numParcelas;
        private ComboBox cboFormaPagamento;
        private Label lblPD;
        private Label lblFP;
        private Label label1;
    }
}