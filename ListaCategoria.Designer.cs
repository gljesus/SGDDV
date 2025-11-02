namespace Trabalho
{
    partial class ListaCategoria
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
            lvwCategorias = new ListView();
            lblPesquisar = new Label();
            btnAdicionar = new Button();
            txtPesquisar = new TextBox();
            btnExcluir = new Button();
            btnEditar = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lvwCategorias);
            panel1.Controls.Add(lblPesquisar);
            panel1.Controls.Add(btnAdicionar);
            panel1.Controls.Add(txtPesquisar);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(btnEditar);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(428, 433);
            panel1.TabIndex = 0;
            // 
            // lvwCategorias
            // 
            lvwCategorias.Location = new Point(61, 104);
            lvwCategorias.Name = "lvwCategorias";
            lvwCategorias.Size = new Size(307, 189);
            lvwCategorias.TabIndex = 14;
            lvwCategorias.UseCompatibleStateImageBehavior = false;
            // 
            // lblPesquisar
            // 
            lblPesquisar.AutoSize = true;
            lblPesquisar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPesquisar.Location = new Point(61, 22);
            lblPesquisar.Name = "lblPesquisar";
            lblPesquisar.Size = new Size(159, 17);
            lblPesquisar.TabIndex = 13;
            lblPesquisar.Text = "Pesquisar por nome:";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Font = new Font("Segoe UI", 7F);
            btnAdicionar.Location = new Point(61, 299);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(101, 25);
            btnAdicionar.TabIndex = 11;
            btnAdicionar.Text = "Nova categoria";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(61, 42);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(307, 27);
            txtPesquisar.TabIndex = 12;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(58, 349);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(96, 40);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.HotTrack;
            btnEditar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(200, 349);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(168, 40);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar produto";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // ListaCategoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(454, 457);
            Controls.Add(panel1);
            Name = "ListaCategoria";
            Text = "ListaCategoria";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ListView lvwCategorias;
        private Label lblPesquisar;
        private Button btnAdicionar;
        private TextBox txtPesquisar;
        private Button btnExcluir;
        private Button btnEditar;
    }
}