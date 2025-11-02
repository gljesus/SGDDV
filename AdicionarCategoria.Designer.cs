namespace Trabalho
{
    partial class AdicionarCategoria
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
            lblAlertaCampos = new Label();
            lblSalvo = new Label();
            lblAlerta = new Label();
            txtNome = new TextBox();
            lblNome = new Label();
            label1 = new Label();
            btnSalvar = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblAlertaCampos);
            panel1.Controls.Add(lblSalvo);
            panel1.Controls.Add(lblAlerta);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(lblNome);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnSalvar);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(364, 184);
            panel1.TabIndex = 0;
            // 
            // lblAlertaCampos
            // 
            lblAlertaCampos.AutoSize = true;
            lblAlertaCampos.Font = new Font("Segoe UI", 7F);
            lblAlertaCampos.ForeColor = Color.Red;
            lblAlertaCampos.Location = new Point(257, 105);
            lblAlertaCampos.Name = "lblAlertaCampos";
            lblAlertaCampos.Size = new Size(85, 15);
            lblAlertaCampos.TabIndex = 6;
            lblAlertaCampos.Text = "Digite o nome.";
            lblAlertaCampos.Visible = false;
            // 
            // lblSalvo
            // 
            lblSalvo.AutoSize = true;
            lblSalvo.BackColor = Color.MidnightBlue;
            lblSalvo.Font = new Font("Segoe UI", 8F);
            lblSalvo.ForeColor = Color.DeepSkyBlue;
            lblSalvo.Location = new Point(125, 115);
            lblSalvo.Name = "lblSalvo";
            lblSalvo.Size = new Size(142, 19);
            lblSalvo.TabIndex = 5;
            lblSalvo.Text = "Categoria cadastrada!";
            lblSalvo.Visible = false;
            // 
            // lblAlerta
            // 
            lblAlerta.AutoSize = true;
            lblAlerta.Font = new Font("Segoe UI", 7F);
            lblAlerta.ForeColor = Color.Red;
            lblAlerta.Location = new Point(220, 59);
            lblAlerta.Name = "lblAlerta";
            lblAlerta.Size = new Size(122, 15);
            lblAlerta.TabIndex = 4;
            lblAlerta.Text = "Categoria já existente.";
            lblAlerta.Visible = false;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 8F);
            txtNome.Location = new Point(79, 77);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(263, 25);
            txtNome.TabIndex = 3;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(18, 77);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 20);
            lblNome.TabIndex = 2;
            lblNome.Text = "Nome:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 16F);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(40, 12);
            label1.Name = "label1";
            label1.Size = new Size(285, 32);
            label1.TabIndex = 1;
            label1.Text = "Cadastrar Categoria";
            label1.Click += label1_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.Location = new Point(99, 137);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(180, 34);
            btnSalvar.TabIndex = 0;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // AdicionarCategoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 208);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AdicionarCategoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdicionarCategoria";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtNome;
        private Label lblNome;
        private Label label1;
        private Button btnSalvar;
        private Label lblAlerta;
        private Label lblSalvo;
        private Label lblAlertaCampos;
    }
}