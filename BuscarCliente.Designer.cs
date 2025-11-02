namespace Trabalho
{
    partial class BuscarCliente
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
            btnPagarDivida = new Button();
            btnAutorizar = new Button();
            pnlDados = new Panel();
            lblStatus = new Label();
            lblCpf = new Label();
            lblEmail = new Label();
            lblNome = new Label();
            lblCpfText = new Label();
            lblEmailText = new Label();
            lblNomeText = new Label();
            lblCliente = new Label();
            txtPesquisar = new TextBox();
            lstPesquisar = new ListBox();
            btnCadastrar = new Button();
            btnCompra = new Button();
            lblDados = new Label();
            panel1.SuspendLayout();
            pnlDados.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnPagarDivida);
            panel1.Controls.Add(btnAutorizar);
            panel1.Controls.Add(pnlDados);
            panel1.Controls.Add(lblCliente);
            panel1.Controls.Add(txtPesquisar);
            panel1.Controls.Add(lstPesquisar);
            panel1.Controls.Add(btnCadastrar);
            panel1.Controls.Add(btnCompra);
            panel1.Controls.Add(lblDados);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(751, 329);
            panel1.TabIndex = 0;
            // 
            // btnPagarDivida
            // 
            btnPagarDivida.BackColor = Color.Red;
            btnPagarDivida.Font = new Font("Arial Rounded MT Bold", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPagarDivida.Location = new Point(623, 235);
            btnPagarDivida.Name = "btnPagarDivida";
            btnPagarDivida.Size = new Size(112, 28);
            btnPagarDivida.TabIndex = 15;
            btnPagarDivida.Text = "Quitar Divida";
            btnPagarDivida.UseVisualStyleBackColor = false;
            btnPagarDivida.Visible = false;
            btnPagarDivida.Click += btnPagarDivida_Click;
            // 
            // btnAutorizar
            // 
            btnAutorizar.BackColor = SystemColors.HotTrack;
            btnAutorizar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAutorizar.Location = new Point(574, 284);
            btnAutorizar.Name = "btnAutorizar";
            btnAutorizar.Size = new Size(161, 42);
            btnAutorizar.TabIndex = 14;
            btnAutorizar.Text = "Autorizar (Gerente)";
            btnAutorizar.UseVisualStyleBackColor = false;
            btnAutorizar.Visible = false;
            btnAutorizar.Click += btnConfirmar_Click;
            // 
            // pnlDados
            // 
            pnlDados.BackColor = Color.White;
            pnlDados.Controls.Add(lblStatus);
            pnlDados.Controls.Add(lblCpf);
            pnlDados.Controls.Add(lblEmail);
            pnlDados.Controls.Add(lblNome);
            pnlDados.Controls.Add(lblCpfText);
            pnlDados.Controls.Add(lblEmailText);
            pnlDados.Controls.Add(lblNomeText);
            pnlDados.Location = new Point(388, 103);
            pnlDados.Margin = new Padding(3, 4, 3, 4);
            pnlDados.Name = "pnlDados";
            pnlDados.Size = new Size(347, 127);
            pnlDados.TabIndex = 13;
            pnlDados.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(10, 82);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(164, 23);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status: Verificando...";
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCpf.Location = new Point(60, 59);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(39, 23);
            lblCpf.TabIndex = 6;
            lblCpf.Text = "text";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(65, 36);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 23);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "text";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(65, 13);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(39, 23);
            lblNome.TabIndex = 4;
            lblNome.Text = "text";
            // 
            // lblCpfText
            // 
            lblCpfText.AutoSize = true;
            lblCpfText.Font = new Font("Arial Rounded MT Bold", 10F);
            lblCpfText.Location = new Point(10, 59);
            lblCpfText.Name = "lblCpfText";
            lblCpfText.Size = new Size(44, 20);
            lblCpfText.TabIndex = 3;
            lblCpfText.Text = "Cpf:";
            // 
            // lblEmailText
            // 
            lblEmailText.AutoSize = true;
            lblEmailText.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmailText.Location = new Point(10, 36);
            lblEmailText.Name = "lblEmailText";
            lblEmailText.Size = new Size(60, 20);
            lblEmailText.TabIndex = 2;
            lblEmailText.Text = "Email:";
            // 
            // lblNomeText
            // 
            lblNomeText.AutoSize = true;
            lblNomeText.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeText.Location = new Point(10, 14);
            lblNomeText.Name = "lblNomeText";
            lblNomeText.Size = new Size(62, 20);
            lblNomeText.TabIndex = 1;
            lblNomeText.Text = "Nome:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCliente.Location = new Point(26, 32);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(168, 17);
            lblCliente.TabIndex = 12;
            lblCliente.Text = "Pesquisar por cliente:";
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(26, 53);
            txtPesquisar.Margin = new Padding(3, 4, 3, 4);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(325, 27);
            txtPesquisar.TabIndex = 10;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            txtPesquisar.Enter += txtPesquisar_Enter;
            txtPesquisar.KeyUp += txtPesquisar_KeyUp;
            txtPesquisar.Leave += txtPesquisar_Leave;
            // 
            // lstPesquisar
            // 
            lstPesquisar.FormattingEnabled = true;
            lstPesquisar.Location = new Point(26, 102);
            lstPesquisar.Margin = new Padding(3, 4, 3, 4);
            lstPesquisar.Name = "lstPesquisar";
            lstPesquisar.Size = new Size(325, 124);
            lstPesquisar.TabIndex = 11;
            lstPesquisar.Visible = false;
            lstPesquisar.Click += lstPesquisar_Click;
            lstPesquisar.SelectedIndexChanged += lstPesquisar_SelectedIndexChanged;
            lstPesquisar.Enter += lstPesquisar_Enter;
            lstPesquisar.Leave += lstPesquisar_Leave;
            // 
            // btnCadastrar
            // 
            btnCadastrar.AutoSize = true;
            btnCadastrar.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnCadastrar.Location = new Point(26, 234);
            btnCadastrar.Margin = new Padding(3, 4, 3, 4);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(119, 29);
            btnCadastrar.TabIndex = 8;
            btnCadastrar.Text = "É novo na loja?";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnCompra
            // 
            btnCompra.AutoSize = true;
            btnCompra.BackColor = SystemColors.HotTrack;
            btnCompra.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompra.Location = new Point(574, 287);
            btnCompra.Margin = new Padding(3, 4, 3, 4);
            btnCompra.Name = "btnCompra";
            btnCompra.Size = new Size(161, 42);
            btnCompra.TabIndex = 9;
            btnCompra.Text = "Iniciar compra";
            btnCompra.UseVisualStyleBackColor = false;
            btnCompra.Click += btnCompra_Click;
            // 
            // lblDados
            // 
            lblDados.AutoSize = true;
            lblDados.Font = new Font("Arial Rounded MT Bold", 9F);
            lblDados.Location = new Point(388, 63);
            lblDados.Name = "lblDados";
            lblDados.Size = new Size(137, 17);
            lblDados.TabIndex = 0;
            lblDados.Text = "Confirmar Dados:";
            // 
            // BuscarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 360);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "BuscarCliente";
            Text = "ListaClientes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlDados.ResumeLayout(false);
            pnlDados.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtPesquisar;
        private ListBox lstPesquisar;
        private Button btnCadastrar;
        private Button btnCompra;
        private Label lblCliente;
        private Panel pnlDados;
        private Label lblCpf;
        private Label lblEmail;
        private Label lblNome;
        private Label lblCpfText;
        private Label lblEmailText;
        private Label lblNomeText;
        private Label lblDados;
        private Label lblStatus;
        private Button btnAutorizar;
        private Button btnPagarDivida;
    }
}