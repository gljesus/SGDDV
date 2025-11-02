namespace Trabalho
{
    partial class QuitarDivida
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
            label2 = new Label();
            label1 = new Label();
            btnQuitar = new Button();
            lblDataPagamento = new Label();
            dtpDataPagamento = new DateTimePicker();
            txtValorFinal = new TextBox();
            txtMultaTotal = new TextBox();
            lblValorFinal = new Label();
            lblMultaTotal = new Label();
            btnSelecionarTodas = new Button();
            dgvParcelas = new DataGridView();
            cboCompras = new ComboBox();
            cboCliente = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParcelas).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnQuitar);
            panel1.Controls.Add(lblDataPagamento);
            panel1.Controls.Add(dtpDataPagamento);
            panel1.Controls.Add(txtValorFinal);
            panel1.Controls.Add(txtMultaTotal);
            panel1.Controls.Add(lblValorFinal);
            panel1.Controls.Add(lblMultaTotal);
            panel1.Controls.Add(btnSelecionarTodas);
            panel1.Controls.Add(dgvParcelas);
            panel1.Controls.Add(cboCompras);
            panel1.Controls.Add(cboCliente);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(970, 455);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 157);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 13;
            label2.Text = "Selecione a compra:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 25);
            label1.Name = "label1";
            label1.Size = new Size(137, 20);
            label1.TabIndex = 12;
            label1.Text = "Selecione o cliente:";
            // 
            // btnQuitar
            // 
            btnQuitar.BackColor = SystemColors.HotTrack;
            btnQuitar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuitar.Location = new Point(850, 402);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(106, 38);
            btnQuitar.TabIndex = 11;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // lblDataPagamento
            // 
            lblDataPagamento.AutoSize = true;
            lblDataPagamento.Location = new Point(22, 341);
            lblDataPagamento.Name = "lblDataPagamento";
            lblDataPagamento.Size = new Size(145, 20);
            lblDataPagamento.TabIndex = 10;
            lblDataPagamento.Text = "Data do Pagamento:";
            // 
            // dtpDataPagamento
            // 
            dtpDataPagamento.Location = new Point(22, 364);
            dtpDataPagamento.Name = "dtpDataPagamento";
            dtpDataPagamento.Size = new Size(250, 27);
            dtpDataPagamento.TabIndex = 9;
            // 
            // txtValorFinal
            // 
            txtValorFinal.Location = new Point(449, 366);
            txtValorFinal.Name = "txtValorFinal";
            txtValorFinal.Size = new Size(125, 27);
            txtValorFinal.TabIndex = 8;
            // 
            // txtMultaTotal
            // 
            txtMultaTotal.Location = new Point(298, 366);
            txtMultaTotal.Name = "txtMultaTotal";
            txtMultaTotal.Size = new Size(125, 27);
            txtMultaTotal.TabIndex = 7;
            // 
            // lblValorFinal
            // 
            lblValorFinal.AutoSize = true;
            lblValorFinal.Location = new Point(449, 343);
            lblValorFinal.Name = "lblValorFinal";
            lblValorFinal.Size = new Size(81, 20);
            lblValorFinal.TabIndex = 5;
            lblValorFinal.Text = "Valor Final:";
            // 
            // lblMultaTotal
            // 
            lblMultaTotal.AutoSize = true;
            lblMultaTotal.Location = new Point(298, 343);
            lblMultaTotal.Name = "lblMultaTotal";
            lblMultaTotal.Size = new Size(87, 20);
            lblMultaTotal.TabIndex = 4;
            lblMultaTotal.Text = "Multa Total:";
            // 
            // btnSelecionarTodas
            // 
            btnSelecionarTodas.Font = new Font("Segoe UI", 7F);
            btnSelecionarTodas.Location = new Point(173, 180);
            btnSelecionarTodas.Name = "btnSelecionarTodas";
            btnSelecionarTodas.Size = new Size(107, 28);
            btnSelecionarTodas.TabIndex = 3;
            btnSelecionarTodas.Text = "Selecionar Todas";
            btnSelecionarTodas.UseVisualStyleBackColor = true;
            btnSelecionarTodas.Click += btnSelecionarTodas_Click;
            // 
            // dgvParcelas
            // 
            dgvParcelas.BackgroundColor = Color.White;
            dgvParcelas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParcelas.Location = new Point(286, 3);
            dgvParcelas.Name = "dgvParcelas";
            dgvParcelas.RowHeadersWidth = 51;
            dgvParcelas.Size = new Size(670, 318);
            dgvParcelas.TabIndex = 2;
            dgvParcelas.CellValueChanged += dgvParcelas_CellValueChanged;
            dgvParcelas.CurrentCellDirtyStateChanged += dgvParcelas_CurrentCellDirtyStateChanged;
            // 
            // cboCompras
            // 
            cboCompras.FormattingEnabled = true;
            cboCompras.Location = new Point(16, 180);
            cboCompras.Name = "cboCompras";
            cboCompras.Size = new Size(151, 28);
            cboCompras.TabIndex = 1;
            cboCompras.SelectedIndexChanged += cboCompras_SelectedIndexChanged;
            // 
            // cboCliente
            // 
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(22, 48);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(145, 28);
            cboCliente.TabIndex = 0;
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
            // 
            // QuitarDivida
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 479);
            Controls.Add(panel1);
            Name = "QuitarDivida";
            Text = "QuitarDivida";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParcelas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox cboCliente;
        private Button btnSelecionarTodas;
        private DataGridView dgvParcelas;
        private ComboBox cboCompras;
        private Button btnQuitar;
        private Label lblDataPagamento;
        private DateTimePicker dtpDataPagamento;
        private TextBox txtValorFinal;
        private TextBox txtMultaTotal;
        private Label lblValorFinal;
        private Label lblMultaTotal;
        private Label label2;
        private Label label1;
    }
}