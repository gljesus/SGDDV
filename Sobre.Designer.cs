namespace Trabalho
{
    partial class Sobre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sobre));
            panel1 = new Panel();
            lblSGU = new Label();
            lblTT = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblSGU);
            panel1.Controls.Add(lblTT);
            panel1.Location = new Point(10, 9);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(481, 225);
            panel1.TabIndex = 0;
            // 
            // lblSGU
            // 
            lblSGU.AutoSize = true;
            lblSGU.Font = new Font("Microsoft Sans Serif", 14F);
            lblSGU.ForeColor = SystemColors.HotTrack;
            lblSGU.Location = new Point(23, 14);
            lblSGU.Name = "lblSGU";
            lblSGU.Size = new Size(378, 24);
            lblSGU.TabIndex = 1;
            lblSGU.Text = "Sistema de Gestão de Usuários - Versão 1.0";
            // 
            // lblTT
            // 
            lblTT.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTT.AutoSize = true;
            lblTT.Location = new Point(23, 51);
            lblTT.Name = "lblTT";
            lblTT.Size = new Size(412, 150);
            lblTT.TabIndex = 0;
            lblTT.Text = resources.GetString("lblTT.Text");
            // 
            // Sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 243);
            Controls.Add(panel1);
            Cursor = Cursors.SizeNS;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Sobre";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sobre";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblSGU;
        private Label lblTT;
    }
}