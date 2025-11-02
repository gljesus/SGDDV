namespace Trabalho
{
    partial class CadastroCliente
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
            lblErroCampos = new Label();
            mskTelefone = new MaskedTextBox();
            lblAlertaTelefone = new Label();
            lblAlertaCpf = new Label();
            lblClienteSalvo = new Label();
            btnSalvar = new Button();
            lblTelefone = new Label();
            lblCpf = new Label();
            lblNome = new Label();
            txtCpf = new TextBox();
            txtNome = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblErroCampos);
            panel1.Controls.Add(mskTelefone);
            panel1.Controls.Add(lblAlertaTelefone);
            panel1.Controls.Add(lblAlertaCpf);
            panel1.Controls.Add(lblClienteSalvo);
            panel1.Controls.Add(btnSalvar);
            panel1.Controls.Add(lblTelefone);
            panel1.Controls.Add(lblCpf);
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(txtCpf);
            panel1.Controls.Add(txtNome);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(369, 390);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14F);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(77, 21);
            label1.Name = "label1";
            label1.Size = new Size(242, 28);
            label1.TabIndex = 12;
            label1.Text = "Cadastro de Cliente";
            // 
            // lblErroCampos
            // 
            lblErroCampos.AutoSize = true;
            lblErroCampos.Font = new Font("Segoe UI", 8F);
            lblErroCampos.ForeColor = Color.Red;
            lblErroCampos.Location = new Point(132, 265);
            lblErroCampos.Name = "lblErroCampos";
            lblErroCampos.Size = new Size(225, 19);
            lblErroCampos.TabIndex = 11;
            lblErroCampos.Text = "Os campos nao foram preenchdios.";
            lblErroCampos.Visible = false;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(23, 235);
            mskTelefone.Mask = "(99) 0 0000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(334, 27);
            mskTelefone.TabIndex = 10;
            mskTelefone.TextChanged += mskTelefone_TextChanged;
            mskTelefone.KeyUp += mskTelefone_KeyUp;
            // 
            // lblAlertaTelefone
            // 
            lblAlertaTelefone.AutoSize = true;
            lblAlertaTelefone.Font = new Font("Segoe UI", 8F);
            lblAlertaTelefone.ForeColor = Color.Red;
            lblAlertaTelefone.Location = new Point(210, 214);
            lblAlertaTelefone.Name = "lblAlertaTelefone";
            lblAlertaTelefone.Size = new Size(147, 19);
            lblAlertaTelefone.TabIndex = 9;
            lblAlertaTelefone.Text = "Telefone já cadastrado.";
            lblAlertaTelefone.Visible = false;
            // 
            // lblAlertaCpf
            // 
            lblAlertaCpf.AutoSize = true;
            lblAlertaCpf.Font = new Font("Segoe UI", 8F);
            lblAlertaCpf.ForeColor = Color.Red;
            lblAlertaCpf.Location = new Point(236, 144);
            lblAlertaCpf.Name = "lblAlertaCpf";
            lblAlertaCpf.Size = new Size(121, 19);
            lblAlertaCpf.TabIndex = 8;
            lblAlertaCpf.Text = "CPF já cadastrado.";
            lblAlertaCpf.Visible = false;
            // 
            // lblClienteSalvo
            // 
            lblClienteSalvo.AutoSize = true;
            lblClienteSalvo.BackColor = SystemColors.MenuHighlight;
            lblClienteSalvo.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            lblClienteSalvo.ForeColor = SystemColors.InactiveCaptionText;
            lblClienteSalvo.Location = new Point(132, 307);
            lblClienteSalvo.Name = "lblClienteSalvo";
            lblClienteSalvo.Size = new Size(91, 19);
            lblClienteSalvo.TabIndex = 7;
            lblClienteSalvo.Text = "Cliente Salvo";
            lblClienteSalvo.Visible = false;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.ForeColor = SystemColors.ActiveCaptionText;
            btnSalvar.Location = new Point(41, 329);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(278, 41);
            btnSalvar.TabIndex = 6;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefone.Location = new Point(22, 212);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(71, 20);
            lblTelefone.TabIndex = 5;
            lblTelefone.Text = "Telefone:";
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCpf.Location = new Point(22, 144);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(39, 20);
            lblCpf.TabIndex = 4;
            lblCpf.Text = "CPF:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(22, 79);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 20);
            lblNome.TabIndex = 3;
            lblNome.Text = "Nome:";
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(22, 167);
            txtCpf.MaxLength = 11;
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(334, 27);
            txtCpf.TabIndex = 1;
            txtCpf.TextChanged += txtCpf_TextChanged;
            txtCpf.KeyPress += txtCpf_KeyPress;
            txtCpf.KeyUp += txtCpf_KeyUp;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(22, 102);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(334, 27);
            txtNome.TabIndex = 0;
            txtNome.TextChanged += txtNome_TextChanged;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // CadastroCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(393, 414);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "CadastroCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CadastroCliente";
            FormClosed += CadastroCliente_FormClosed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTelefone;
        private Label lblCpf;
        private Label lblNome;
        private TextBox txtCpf;
        private TextBox txtNome;
        private Button btnSalvar;
        private Label lblClienteSalvo;
        private Label lblAlertaTelefone;
        private Label lblAlertaCpf;
        private MaskedTextBox mskTelefone;
        private Label lblErroCampos;
        private Label label1;
    }
}