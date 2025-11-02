namespace Trabalho
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            lblLogin = new Label();
            label1 = new Label();
            lblAviso = new Label();
            txtSenha = new TextBox();
            txtUsuario = new TextBox();
            lblSenha = new Label();
            lblUsuario = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblLogin);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblAviso);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(lblSenha);
            panel1.Controls.Add(lblUsuario);
            panel1.Font = new Font("Segoe UI", 9F);
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(3, -3);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(315, 220);
            panel1.TabIndex = 0;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogin.ForeColor = SystemColors.HotTrack;
            lblLogin.Location = new Point(111, 21);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(96, 34);
            lblLogin.TabIndex = 7;
            lblLogin.Text = "Login";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = SystemColors.AppWorkspace;
            label1.Location = new Point(231, 31);
            label1.Name = "label1";
            label1.Size = new Size(50, 23);
            label1.TabIndex = 6;
            label1.Text = "Enter";
            label1.Visible = false;
            label1.Click += label1_Click;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.BackColor = Color.MidnightBlue;
            lblAviso.Font = new Font("Arial Rounded MT Bold", 8F);
            lblAviso.ForeColor = Color.DeepSkyBlue;
            lblAviso.Location = new Point(22, 199);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(190, 16);
            lblAviso.TabIndex = 5;
            lblAviso.Text = "Senha ou Usuário Inválidos";
            lblAviso.Visible = false;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 9F);
            txtSenha.Location = new Point(22, 158);
            txtSenha.Margin = new Padding(3, 4, 3, 4);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '•';
            txtSenha.Size = new Size(275, 27);
            txtSenha.TabIndex = 3;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(22, 95);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(275, 27);
            txtUsuario.TabIndex = 2;
            txtUsuario.KeyUp += txtUsuario_KeyUp;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(22, 126);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(69, 28);
            lblSenha.TabIndex = 1;
            lblSenha.Text = "Senha:";
            lblSenha.Click += label2_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(22, 63);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(83, 28);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 230);
            Controls.Add(panel1);
            ForeColor = SystemColors.AppWorkspace;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            VisibleChanged += Login_VisibleChanged_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtSenha;
        private TextBox txtUsuario;
        private Label lblSenha;
        private Label lblUsuario;
        private Label lblAviso;
        private Label label1;
        private Label lblLogin;
    }
}
