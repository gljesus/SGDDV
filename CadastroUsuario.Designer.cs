namespace TrabalhoGgM
{
    partial class CadastroUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadastroUsuario));
            panel1 = new Panel();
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
            panel1.Location = new Point(12, 13);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(388, 398);
            panel1.TabIndex = 0;
            // 
            // lblErro
            // 
            lblErro.AutoSize = true;
            lblErro.ForeColor = Color.Red;
            lblErro.Location = new Point(154, 290);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(195, 20);
            lblErro.TabIndex = 19;
            lblErro.Text = "Os campos são obrigatórios";
            lblErro.Visible = false;
            lblErro.Click += lblErro_Click;
            // 
            // lblAlertaUsuario
            // 
            lblAlertaUsuario.AutoSize = true;
            lblAlertaUsuario.ForeColor = Color.Red;
            lblAlertaUsuario.Location = new Point(154, 291);
            lblAlertaUsuario.Name = "lblAlertaUsuario";
            lblAlertaUsuario.Size = new Size(205, 20);
            lblAlertaUsuario.TabIndex = 18;
            lblAlertaUsuario.Text = "Nome de usuário já existente.";
            lblAlertaUsuario.Visible = false;
            lblAlertaUsuario.Click += lblAlertaUsuario_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(18, 90);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(341, 27);
            txtEmail.TabIndex = 17;
            txtEmail.TextChanged += txtNomeUsuario_TextChanged;
            txtEmail.KeyUp += txtEmail_KeyUp;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(18, 35);
            txtNome.Margin = new Padding(3, 4, 3, 4);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(341, 27);
            txtNome.TabIndex = 16;
            txtNome.TextChanged += txtNomeUsuario_TextChanged;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(18, 255);
            txtSenha.Margin = new Padding(3, 4, 3, 4);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(341, 27);
            txtSenha.TabIndex = 15;
            txtSenha.TextChanged += txtNomeUsuario_TextChanged;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.Location = new Point(18, 200);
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
            lblUsuarioSalvo.Location = new Point(139, 291);
            lblUsuarioSalvo.Name = "lblUsuarioSalvo";
            lblUsuarioSalvo.Size = new Size(103, 20);
            lblUsuarioSalvo.TabIndex = 13;
            lblUsuarioSalvo.Text = "Usuario Salvo";
            lblUsuarioSalvo.Visible = false;
            // 
            // mskTelefone
            // 
            mskTelefone.Location = new Point(18, 145);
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
            btnSalvarUsuario.Location = new Point(32, 322);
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
            lblTelefone.Location = new Point(18, 121);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(71, 20);
            lblTelefone.TabIndex = 9;
            lblTelefone.Text = "Telefone:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(18, 66);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 20);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(18, 11);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 20);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome:";
            // 
            // chkGerente
            // 
            chkGerente.AutoSize = true;
            chkGerente.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkGerente.Location = new Point(18, 290);
            chkGerente.Margin = new Padding(3, 4, 3, 4);
            chkGerente.Name = "chkGerente";
            chkGerente.Size = new Size(80, 24);
            chkGerente.TabIndex = 4;
            chkGerente.Text = "Gerente";
            chkGerente.UseVisualStyleBackColor = true;
            chkGerente.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // lblSenhaUsuario
            // 
            lblSenhaUsuario.AutoSize = true;
            lblSenhaUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenhaUsuario.Location = new Point(18, 231);
            lblSenhaUsuario.Name = "lblSenhaUsuario";
            lblSenhaUsuario.Size = new Size(55, 20);
            lblSenhaUsuario.TabIndex = 2;
            lblSenhaUsuario.Text = "Senha:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(18, 176);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(66, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // CadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 413);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "CadastroUsuario";
            Text = "CadastroUsuario";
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
    }
}