namespace Trabalho
{
    partial class CadastroFuncionário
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadastroFuncionário));
            panel1 = new Panel();
            btnListaFuncionarios = new Button();
            lblErroTelefone = new Label();
            lblCF = new Label();
            cmbPerfil = new ComboBox();
            lblPerfil = new Label();
            lblErroCampos = new Label();
            lblErroEmail = new Label();
            lblErro = new Label();
            lblAlertaUsuario = new Label();
            txtEmail = new TextBox();
            txtNome = new TextBox();
            txtSenha = new TextBox();
            txtNomeUsuario = new TextBox();
            lblUsuarioSalvo = new Label();
            mskTelefone = new MaskedTextBox();
            btnSalvarUsuario = new Button();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblNome = new Label();
            chkGerente = new CheckBox();
            lblSenhaUsuario = new Label();
            lblUsuario = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnListaFuncionarios);
            panel1.Controls.Add(lblErroTelefone);
            panel1.Controls.Add(lblCF);
            panel1.Controls.Add(cmbPerfil);
            panel1.Controls.Add(lblPerfil);
            panel1.Controls.Add(lblErroCampos);
            panel1.Controls.Add(lblErroEmail);
            panel1.Controls.Add(lblErro);
            panel1.Controls.Add(lblAlertaUsuario);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtNomeUsuario);
            panel1.Controls.Add(lblUsuarioSalvo);
            panel1.Controls.Add(mskTelefone);
            panel1.Controls.Add(btnSalvarUsuario);
            panel1.Controls.Add(lblTelefone);
            panel1.Controls.Add(lblEmail);
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(chkGerente);
            panel1.Controls.Add(lblSenhaUsuario);
            panel1.Controls.Add(lblUsuario);
            panel1.Location = new Point(11, 13);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(399, 571);
            panel1.TabIndex = 0;
            // 
            // btnListaFuncionarios
            // 
            btnListaFuncionarios.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnListaFuncionarios.Location = new Point(108, 81);
            btnListaFuncionarios.Name = "btnListaFuncionarios";
            btnListaFuncionarios.Size = new Size(201, 29);
            btnListaFuncionarios.TabIndex = 28;
            btnListaFuncionarios.Text = "Lista de Funcionários";
            btnListaFuncionarios.UseVisualStyleBackColor = true;
            btnListaFuncionarios.Click += btnListaFuncionarios_Click;
            // 
            // lblErroTelefone
            // 
            lblErroTelefone.AutoSize = true;
            lblErroTelefone.Font = new Font("Segoe UI", 8F);
            lblErroTelefone.ForeColor = Color.Red;
            lblErroTelefone.Location = new Point(242, 251);
            lblErroTelefone.Name = "lblErroTelefone";
            lblErroTelefone.Size = new Size(134, 19);
            lblErroTelefone.TabIndex = 25;
            lblErroTelefone.Text = "Telefone já existente.";
            lblErroTelefone.Visible = false;
            // 
            // lblCF
            // 
            lblCF.AutoSize = true;
            lblCF.Font = new Font("Microsoft Sans Serif", 18F);
            lblCF.ForeColor = SystemColors.Highlight;
            lblCF.Location = new Point(22, 42);
            lblCF.Name = "lblCF";
            lblCF.Size = new Size(342, 36);
            lblCF.TabIndex = 24;
            lblCF.Text = "Cadastro de Funcionário";
            // 
            // cmbPerfil
            // 
            cmbPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPerfil.Font = new Font("Segoe UI", 8F);
            cmbPerfil.FormattingEnabled = true;
            cmbPerfil.Items.AddRange(new object[] { "Gerente", "Vendedor", "Operador de Caixa" });
            cmbPerfil.Location = new Point(34, 437);
            cmbPerfil.Name = "cmbPerfil";
            cmbPerfil.Size = new Size(137, 25);
            cmbPerfil.TabIndex = 23;
            // 
            // lblPerfil
            // 
            lblPerfil.AutoSize = true;
            lblPerfil.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPerfil.Location = new Point(34, 415);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(48, 20);
            lblPerfil.TabIndex = 22;
            lblPerfil.Text = "Perfil:";
            lblPerfil.Click += label1_Click_1;
            // 
            // lblErroCampos
            // 
            lblErroCampos.AutoSize = true;
            lblErroCampos.Font = new Font("Segoe UI", 8F);
            lblErroCampos.ForeColor = Color.Red;
            lblErroCampos.Location = new Point(193, 413);
            lblErroCampos.Name = "lblErroCampos";
            lblErroCampos.Size = new Size(183, 19);
            lblErroCampos.TabIndex = 21;
            lblErroCampos.Text = "Os campos são obrigatórios.";
            lblErroCampos.Visible = false;
            // 
            // lblErroEmail
            // 
            lblErroEmail.AutoSize = true;
            lblErroEmail.BackColor = SystemColors.Control;
            lblErroEmail.Font = new Font("Segoe UI", 7F);
            lblErroEmail.ForeColor = Color.Red;
            lblErroEmail.Location = new Point(275, 197);
            lblErroEmail.Name = "lblErroEmail";
            lblErroEmail.Size = new Size(100, 15);
            lblErroEmail.TabIndex = 20;
            lblErroEmail.Text = "Email já existente.";
            lblErroEmail.Visible = false;
            lblErroEmail.Click += label1_Click;
            // 
            // lblErro
            // 
            lblErro.AutoSize = true;
            lblErro.Font = new Font("Segoe UI", 7F);
            lblErro.ForeColor = Color.Red;
            lblErro.Location = new Point(214, 308);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(162, 15);
            lblErro.TabIndex = 19;
            lblErro.Text = "Nome de usuário já existente.";
            lblErro.Visible = false;
            lblErro.Click += lblErro_Click;
            // 
            // lblAlertaUsuario
            // 
            lblAlertaUsuario.AutoSize = true;
            lblAlertaUsuario.Font = new Font("Segoe UI", 7F);
            lblAlertaUsuario.ForeColor = Color.Red;
            lblAlertaUsuario.Location = new Point(214, 308);
            lblAlertaUsuario.Name = "lblAlertaUsuario";
            lblAlertaUsuario.Size = new Size(162, 15);
            lblAlertaUsuario.TabIndex = 18;
            lblAlertaUsuario.Text = "Nome de usuário já existente.";
            lblAlertaUsuario.Visible = false;
            lblAlertaUsuario.Click += lblAlertaUsuario_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(34, 217);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(341, 27);
            txtEmail.TabIndex = 17;
            txtEmail.TextChanged += txtEmail_TextChanged;
            txtEmail.KeyUp += txtEmail_KeyUp;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(34, 163);
            txtNome.Margin = new Padding(3, 4, 3, 4);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(341, 27);
            txtNome.TabIndex = 16;
            txtNome.TextChanged += txtNomeUsuario_TextChanged;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(34, 381);
            txtSenha.Margin = new Padding(3, 4, 3, 4);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(341, 27);
            txtSenha.TabIndex = 15;
            txtSenha.TextChanged += txtNomeUsuario_TextChanged;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.Location = new Point(34, 327);
            txtNomeUsuario.Margin = new Padding(3, 4, 3, 4);
            txtNomeUsuario.Name = "txtNomeUsuario";
            txtNomeUsuario.Size = new Size(341, 27);
            txtNomeUsuario.TabIndex = 14;
            txtNomeUsuario.TextChanged += txtNomeUsuario_TextChanged;
            txtNomeUsuario.KeyUp += txtNomeUsuario_KeyUp;
            // 
            // lblUsuarioSalvo
            // 
            lblUsuarioSalvo.AutoSize = true;
            lblUsuarioSalvo.BackColor = SystemColors.MenuHighlight;
            lblUsuarioSalvo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuarioSalvo.ForeColor = SystemColors.InactiveCaptionText;
            lblUsuarioSalvo.Location = new Point(142, 480);
            lblUsuarioSalvo.Name = "lblUsuarioSalvo";
            lblUsuarioSalvo.Size = new Size(132, 20);
            lblUsuarioSalvo.TabIndex = 13;
            lblUsuarioSalvo.Text = "Funcionário Salvo";
            lblUsuarioSalvo.Visible = false;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(34, 272);
            mskTelefone.Margin = new Padding(3, 4, 3, 4);
            mskTelefone.Mask = "(99) 0 0000-0000";
            mskTelefone.Name = "mskTelefone";
            mskTelefone.Size = new Size(341, 27);
            mskTelefone.TabIndex = 12;
            mskTelefone.TextChanged += txtNomeUsuario_TextChanged;
            mskTelefone.KeyUp += msktelefone_KeyUp;
            // 
            // btnSalvarUsuario
            // 
            btnSalvarUsuario.BackColor = SystemColors.HotTrack;
            btnSalvarUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSalvarUsuario.Location = new Point(50, 504);
            btnSalvarUsuario.Margin = new Padding(3, 4, 3, 4);
            btnSalvarUsuario.Name = "btnSalvarUsuario";
            btnSalvarUsuario.Size = new Size(314, 44);
            btnSalvarUsuario.TabIndex = 11;
            btnSalvarUsuario.Text = "Salvar";
            btnSalvarUsuario.UseVisualStyleBackColor = false;
            btnSalvarUsuario.Click += btnSalvarUsuario_Click;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefone.Location = new Point(34, 248);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(71, 20);
            lblTelefone.TabIndex = 9;
            lblTelefone.Text = "Telefone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(34, 193);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 20);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(34, 139);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 20);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome:";
            // 
            // chkGerente
            // 
            chkGerente.AutoSize = true;
            chkGerente.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkGerente.Location = new Point(296, 439);
            chkGerente.Margin = new Padding(3, 4, 3, 4);
            chkGerente.Name = "chkGerente";
            chkGerente.Size = new Size(80, 24);
            chkGerente.TabIndex = 4;
            chkGerente.Text = "Gerente";
            chkGerente.UseVisualStyleBackColor = true;
            chkGerente.Visible = false;
            chkGerente.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // lblSenhaUsuario
            // 
            lblSenhaUsuario.AutoSize = true;
            lblSenhaUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenhaUsuario.Location = new Point(34, 357);
            lblSenhaUsuario.Name = "lblSenhaUsuario";
            lblSenhaUsuario.Size = new Size(55, 20);
            lblSenhaUsuario.TabIndex = 2;
            lblSenhaUsuario.Text = "Senha:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(34, 303);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(66, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // CadastroFuncionário
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 596);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "CadastroFuncionário";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CadastroFuncionário";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckBox chkGerente;
        private Label lblSenhaUsuario;
        private Label lblEmail;
        private Label lblNome;
        private Button btnSalvarUsuario;
        private Label lblTelefone;
        private Label lblUsuarioSalvo;
        private Label lblUsuario;
        private TextBox txtEmail;
        private TextBox txtNome;
        private TextBox txtSenha;
        private TextBox txtNomeUsuario;
        private MaskedTextBox mskTelefone;
        private Label lblAlertaUsuario;
        private Label lblErro;
        private Label lblErroEmail;
        private Label lblErroCampos;
        private Label lblPerfil;
        private ComboBox cmbPerfil;
        private Label lblCF;
        private Label lblErroTelefone;
        private Button btnListaFuncionarios;
    }
}