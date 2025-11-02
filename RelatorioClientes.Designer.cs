namespace Trabalho
{
    partial class RelatorioClientes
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
            btnCancelar = new Button();
            lblTotalPeriodo = new Label();
            dgvCompras = new DataGridView();
            lblStatus = new Label();
            label1 = new Label();
            cboCliente = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompras).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(lblTotalPeriodo);
            panel1.Controls.Add(dgvCompras);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cboCliente);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(753, 426);
            panel1.TabIndex = 0;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Font = new Font("Arial Rounded MT Bold", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = SystemColors.ControlText;
            btnCancelar.Location = new Point(31, 358);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(129, 31);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar compra";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTotalPeriodo
            // 
            lblTotalPeriodo.AutoSize = true;
            lblTotalPeriodo.Location = new Point(439, 60);
            lblTotalPeriodo.Name = "lblTotalPeriodo";
            lblTotalPeriodo.Size = new Size(50, 20);
            lblTotalPeriodo.TabIndex = 4;
            lblTotalPeriodo.Text = "label2";
            // 
            // dgvCompras
            // 
            dgvCompras.BackgroundColor = Color.White;
            dgvCompras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCompras.Location = new Point(31, 89);
            dgvCompras.Name = "dgvCompras";
            dgvCompras.RowHeadersWidth = 51;
            dgvCompras.Size = new Size(696, 267);
            dgvCompras.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(489, 362);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 10F);
            label1.Location = new Point(31, 29);
            label1.Name = "label1";
            label1.Size = new Size(169, 20);
            label1.TabIndex = 1;
            label1.Text = "Selecione o cliente:";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(31, 52);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(216, 28);
            cboCliente.TabIndex = 0;
            cboCliente.SelectedIndexChanged += cboClientes_SelectedIndexChanged;
            // 
            // RelatorioClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 450);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "RelatorioClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RelatorioClientes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompras).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblStatus;
        private Label label1;
        private ComboBox cboCliente;
        private Label lblTotalPeriodo;
        private DataGridView dgvCompras;
        private Button btnCancelar;
    }
}