namespace Trabalho
{
    partial class AutorizacaoGerente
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
            lblLogin = new Label();
            btnCancelar = new Button();
            btnConfirmar = new Button();
            lblUsuario = new Label();
            txtSenha = new TextBox();
            lblSenha = new Label();
            txtUsuario = new TextBox();
            lblAviso = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblAviso);
            panel1.Controls.Add(lblLogin);
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(btnConfirmar);
            panel1.Controls.Add(lblUsuario);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(lblSenha);
            panel1.Controls.Add(txtUsuario);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(337, 309);
            panel1.TabIndex = 0;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Arial Rounded MT Bold", 17F);
            lblLogin.ForeColor = SystemColors.HotTrack;
            lblLogin.Location = new Point(16, 33);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(309, 33);
            lblLogin.TabIndex = 8;
            lblLogin.Text = "Autorização Gerente";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Location = new Point(16, 262);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(80, 34);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Negar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.BackColor = Color.LawnGreen;
            btnConfirmar.Location = new Point(118, 262);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(207, 34);
            btnConfirmar.TabIndex = 10;
            btnConfirmar.Text = "Autorizar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(27, 77);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(83, 28);
            lblUsuario.TabIndex = 6;
            lblUsuario.Text = "Usuario:";
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 9F);
            txtSenha.Location = new Point(27, 172);
            txtSenha.Margin = new Padding(3, 4, 3, 4);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '•';
            txtSenha.Size = new Size(275, 27);
            txtSenha.TabIndex = 9;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(27, 140);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(69, 28);
            lblSenha.TabIndex = 7;
            lblSenha.Text = "Senha:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(27, 109);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(275, 27);
            txtUsuario.TabIndex = 8;
            txtUsuario.KeyUp += txtUsuario_KeyUp;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.BackColor = Color.MidnightBlue;
            lblAviso.Font = new Font("Arial Rounded MT Bold", 8F);
            lblAviso.ForeColor = Color.DeepSkyBlue;
            lblAviso.Location = new Point(76, 216);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(190, 16);
            lblAviso.TabIndex = 13;
            lblAviso.Text = "Senha ou Usuário Inválidos";
            lblAviso.Visible = false;
            // 
            // AutorizacaoGerente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 330);
            Controls.Add(panel1);
            Name = "AutorizacaoGerente";
            Text = "AutorizacaoGerente";
            Load += AutorizacaoGerente_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnCancelar;
        private Button btnConfirmar;
        private Label lblUsuario;
        private TextBox txtSenha;
        private Label lblSenha;
        private TextBox txtUsuario;
        private Label lblLogin;
        private Label lblAviso;
    }
}