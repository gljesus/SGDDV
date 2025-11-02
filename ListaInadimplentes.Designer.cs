namespace Trabalho
{
    partial class ListaInadimplentes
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
            btnQuitar = new Button();
            lblPesquisar = new Label();
            txtPesquisar = new TextBox();
            lvwDevedores = new ListView();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(btnQuitar);
            panel1.Controls.Add(lblPesquisar);
            panel1.Controls.Add(txtPesquisar);
            panel1.Controls.Add(lvwDevedores);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(967, 588);
            panel1.TabIndex = 0;
            // 
            // btnQuitar
            // 
            btnQuitar.BackColor = Color.Red;
            btnQuitar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuitar.Location = new Point(27, 534);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(140, 38);
            btnQuitar.TabIndex = 3;
            btnQuitar.Text = "Quitar Dívida";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // lblPesquisar
            // 
            lblPesquisar.AutoSize = true;
            lblPesquisar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPesquisar.Location = new Point(27, 23);
            lblPesquisar.Name = "lblPesquisar";
            lblPesquisar.Size = new Size(205, 17);
            lblPesquisar.TabIndex = 2;
            lblPesquisar.Text = "Pesquisar nome do cliente:";
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(27, 43);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(324, 27);
            txtPesquisar.TabIndex = 1;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged_1;
            // 
            // lvwDevedores
            // 
            lvwDevedores.Location = new Point(27, 79);
            lvwDevedores.Name = "lvwDevedores";
            lvwDevedores.Size = new Size(918, 449);
            lvwDevedores.TabIndex = 0;
            lvwDevedores.UseCompatibleStateImageBehavior = false;
            // 
            // ListaInadimplentes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1009, 612);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ListaInadimplentes";
            Text = "ListaInadimplentes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnQuitar;
        private Label lblPesquisar;
        private TextBox txtPesquisar;
        private ListView lvwDevedores;
    }
}