namespace Trabalho
{
    partial class RelatorioVenda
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
            dtpInicio = new DateTimePicker();
            dtpFim = new DateTimePicker();
            btnFiltrar = new Button();
            dgvRelatorio = new DataGridView();
            Vendedor = new DataGridViewTextBoxColumn();
            TotalVendido = new DataGridViewTextBoxColumn();
            Comissão = new DataGridViewTextBoxColumn();
            lblFimm = new Label();
            lblDataInico = new Label();
            panel1 = new Panel();
            lblFim = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dtpInicio
            // 
            dtpInicio.Location = new Point(17, 36);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(294, 27);
            dtpInicio.TabIndex = 0;
            // 
            // dtpFim
            // 
            dtpFim.Location = new Point(422, 36);
            dtpFim.Name = "dtpFim";
            dtpFim.Size = new Size(292, 27);
            dtpFim.TabIndex = 1;
            // 
            // btnFiltrar
            // 
            btnFiltrar.Location = new Point(17, 69);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(94, 29);
            btnFiltrar.TabIndex = 2;
            btnFiltrar.Text = "Procurar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // dgvRelatorio
            // 
            dgvRelatorio.BackgroundColor = Color.White;
            dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorio.Columns.AddRange(new DataGridViewColumn[] { Vendedor, TotalVendido, Comissão });
            dgvRelatorio.Location = new Point(17, 114);
            dgvRelatorio.Name = "dgvRelatorio";
            dgvRelatorio.RowHeadersWidth = 51;
            dgvRelatorio.Size = new Size(744, 237);
            dgvRelatorio.TabIndex = 3;
            // 
            // Vendedor
            // 
            Vendedor.HeaderText = "Vendedor";
            Vendedor.MinimumWidth = 6;
            Vendedor.Name = "Vendedor";
            Vendedor.Width = 125;
            // 
            // TotalVendido
            // 
            TotalVendido.HeaderText = "TotalVendido";
            TotalVendido.MinimumWidth = 6;
            TotalVendido.Name = "TotalVendido";
            TotalVendido.Width = 125;
            // 
            // Comissão
            // 
            Comissão.HeaderText = "Comissão";
            Comissão.MinimumWidth = 6;
            Comissão.Name = "Comissão";
            Comissão.Width = 125;
            // 
            // lblFimm
            // 
            lblFimm.AutoSize = true;
            lblFimm.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFimm.Location = new Point(422, 16);
            lblFimm.Name = "lblFimm";
            lblFimm.Size = new Size(39, 17);
            lblFimm.TabIndex = 4;
            lblFimm.Text = "Fim:";
            // 
            // lblDataInico
            // 
            lblDataInico.AutoSize = true;
            lblDataInico.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataInico.Location = new Point(17, 16);
            lblDataInico.Name = "lblDataInico";
            lblDataInico.Size = new Size(53, 17);
            lblDataInico.TabIndex = 23;
            lblDataInico.Text = "Inicío:";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblFim);
            panel1.Controls.Add(lblDataInico);
            panel1.Controls.Add(lblFimm);
            panel1.Controls.Add(dgvRelatorio);
            panel1.Controls.Add(btnFiltrar);
            panel1.Controls.Add(dtpFim);
            panel1.Controls.Add(dtpInicio);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 426);
            panel1.TabIndex = 0;
            // 
            // lblFim
            // 
            lblFim.AutoSize = true;
            lblFim.Location = new Point(20, 368);
            lblFim.Name = "lblFim";
            lblFim.Size = new Size(90, 20);
            lblFim.TabIndex = 24;
            lblFim.Text = "Total Venda:";
            // 
            // RelatorioVenda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "RelatorioVenda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RelatorioVenda";
            ((System.ComponentModel.ISupportInitialize)dgvRelatorio).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFim;
        private Button btnFiltrar;
        private DataGridView dgvRelatorio;
        private DataGridViewTextBoxColumn Vendedor;
        private DataGridViewTextBoxColumn TotalVendido;
        private DataGridViewTextBoxColumn Comissão;
        private Label lblFimm;
        private Label lblDataInico;
        private Panel panel1;
        private Label lblFim;
    }
}