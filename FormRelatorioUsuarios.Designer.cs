namespace TrabalhoGgM
{
    partial class FormRelatorioUsuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRelatorioUsuarios));
            lstUsuarios = new ListBox();
            SuspendLayout();
            // 
            // lstUsuarios
            // 
            lstUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstUsuarios.Font = new Font("Consolas", 9.75F);
            lstUsuarios.FormattingEnabled = true;
            lstUsuarios.ItemHeight = 19;
            lstUsuarios.Location = new Point(12, 8);
            lstUsuarios.Margin = new Padding(3, 4, 3, 4);
            lstUsuarios.Name = "lstUsuarios";
            lstUsuarios.Size = new Size(710, 384);
            lstUsuarios.TabIndex = 0;
            // 
            // FormRelatorioUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 429);
            Controls.Add(lstUsuarios);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormRelatorioUsuarios";
            Text = "FormRelatorioUsuarios";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstUsuarios;
    }
}