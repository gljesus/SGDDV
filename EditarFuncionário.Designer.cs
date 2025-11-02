namespace Trabalho
{
    partial class EditarFuncionário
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
            lblPerfil = new Label();
            lblAlertaEmail = new Label();
            lblAlertaTelefone = new Label();
            lblAlerta = new Label();
            label1 = new Label();
            lblDados = new Label();
            Senha = new Label();
            lblTelefone = new Label();
            lblEmail = new Label();
            label2 = new Label();
            lblNome = new Label();
            btnSalvar = new Button();
            txtSenha = new TextBox();
            cmbPerfil = new ComboBox();
            mskTelefone = new MaskedTextBox();
            txtNome = new TextBox();
            txtEmail = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblPerfil);
            panel1.Controls.Add(lblAlertaEmail);
            panel1.Controls.Add(lblAlertaTelefone);
            panel1.Controls.Add(lblAlerta);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblDados);
            panel1.Controls.Add(Senha);
            panel1.Controls.Add(lblTelefone);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(btnSalvar);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(cmbPerfil);
            panel1.Controls.Add(mskTelefone);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(txtEmail);
            panel1.Location = new Point(10, 9);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(299, 271);
            panel1.TabIndex = 0;
            // 
            // lblPerfil
            // 
            lblPerfil.AutoSize = true;
            lblPerfil.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPerfil.Location = new Point(21, 166);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(37, 15);
            lblPerfil.TabIndex = 24;
            lblPerfil.Text = "Perfil:";
            // 
            // lblAlertaEmail
            // 
            lblAlertaEmail.AutoSize = true;
            lblAlertaEmail.Font = new Font("Segoe UI", 7F);
            lblAlertaEmail.ForeColor = Color.Red;
            lblAlertaEmail.Location = new Point(193, 78);
            lblAlertaEmail.Name = "lblAlertaEmail";
            lblAlertaEmail.Size = new Size(81, 12);
            lblAlertaEmail.TabIndex = 15;
            lblAlertaEmail.Text = "Email já existente.";
            // 
            // lblAlertaTelefone
            // 
            lblAlertaTelefone.AutoSize = true;
            lblAlertaTelefone.Font = new Font("Segoe UI", 7F);
            lblAlertaTelefone.ForeColor = Color.Red;
            lblAlertaTelefone.Location = new Point(180, 119);
            lblAlertaTelefone.Name = "lblAlertaTelefone";
            lblAlertaTelefone.Size = new Size(94, 12);
            lblAlertaTelefone.TabIndex = 14;
            lblAlertaTelefone.Text = "Telefone já existente.";
            // 
            // lblAlerta
            // 
            lblAlerta.AutoSize = true;
            lblAlerta.BackColor = Color.MidnightBlue;
            lblAlerta.Font = new Font("Segoe UI", 8F);
            lblAlerta.ForeColor = Color.DeepSkyBlue;
            lblAlerta.Location = new Point(64, 203);
            lblAlerta.Name = "lblAlerta";
            lblAlerta.Size = new Size(172, 13);
            lblAlerta.TabIndex = 13;
            lblAlerta.Text = "Dados atualizados com sucesso!";
            lblAlerta.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(214, 36);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 12;
            // 
            // lblDados
            // 
            lblDados.AutoSize = true;
            lblDados.Font = new Font("Microsoft Sans Serif", 14F);
            lblDados.ForeColor = SystemColors.Highlight;
            lblDados.Location = new Point(69, 8);
            lblDados.Name = "lblDados";
            lblDados.Size = new Size(140, 24);
            lblDados.TabIndex = 11;
            lblDados.Text = "Atualizar Dados";
            // 
            // Senha
            // 
            Senha.AutoSize = true;
            Senha.Location = new Point(252, 219);
            Senha.Name = "Senha";
            Senha.Size = new Size(38, 15);
            Senha.TabIndex = 10;
            Senha.Text = "label5";
            Senha.Visible = false;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefone.Location = new Point(3, 136);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(55, 15);
            lblTelefone.TabIndex = 9;
            lblTelefone.Text = "Telefone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(15, 94);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(221, 243);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 7;
            label2.Text = "label2";
            label2.Visible = false;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(10, 50);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(43, 15);
            lblNome.TabIndex = 6;
            lblNome.Text = "Nome:";
            lblNome.Click += label1_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(74, 224);
            btnSalvar.Margin = new Padding(3, 2, 3, 2);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(143, 34);
            btnSalvar.TabIndex = 5;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(3, 229);
            txtSenha.Margin = new Padding(3, 2, 3, 2);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.Size = new Size(110, 23);
            txtSenha.TabIndex = 4;
            txtSenha.Visible = false;
            // 
            // cmbPerfil
            // 
            cmbPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPerfil.Font = new Font("Segoe UI", 7F);
            cmbPerfil.FormattingEnabled = true;
            cmbPerfil.Items.AddRange(new object[] { "Gerente", "Vendedor", "Operador de Caixa" });
            cmbPerfil.Location = new Point(64, 163);
            cmbPerfil.Margin = new Padding(3, 2, 3, 2);
            cmbPerfil.Name = "cmbPerfil";
            cmbPerfil.Size = new Size(133, 20);
            cmbPerfil.TabIndex = 3;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(64, 133);
            mskTelefone.Margin = new Padding(3, 2, 3, 2);
            mskTelefone.Mask = "(99) 0 0000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(210, 23);
            mskTelefone.TabIndex = 2;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(64, 48);
            txtNome.Margin = new Padding(3, 2, 3, 2);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(210, 23);
            txtNome.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(64, 92);
            txtEmail.Margin = new Padding(3, 2, 3, 2);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(210, 23);
            txtEmail.TabIndex = 0;
            // 
            // EditarFuncionário
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 289);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "EditarFuncionário";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditarFuncionário";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private MaskedTextBox mskTelefone;
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private ComboBox cmbPerfil;
        private Label Senha;
        private Label lblTelefone;
        private Label lblEmail;
        private Label label2;
        private Label lblNome;
        private Button btnSalvar;
        private Label lblDados;
        private Label label1;
        private Label lblAlerta;
        private Label lblAlertaEmail;
        private Label lblAlertaTelefone;
        private Label lblPerfil;
    }
}