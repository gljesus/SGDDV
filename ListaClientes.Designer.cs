namespace Trabalho
{
    partial class ListaClientes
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
            lvwClientes = new ListView();
            lblPesquisar = new Label();
            txtPesquisar = new TextBox();
            btnAdicionar = new Button();
            btnExcluir = new Button();
            btnEditar = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lvwClientes);
            panel1.Controls.Add(lblPesquisar);
            panel1.Controls.Add(txtPesquisar);
            panel1.Controls.Add(btnAdicionar);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(btnEditar);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(872, 443);
            panel1.TabIndex = 0;
            // 
            // lvwClientes
            // 
            lvwClientes.FullRowSelect = true;
            lvwClientes.Location = new Point(25, 51);
            lvwClientes.Name = "lvwClientes";
            lvwClientes.Size = new Size(799, 307);
            lvwClientes.TabIndex = 14;
            lvwClientes.UseCompatibleStateImageBehavior = false;
            lvwClientes.View = View.Details;
            // 
            // lblPesquisar
            // 
            lblPesquisar.AutoSize = true;
            lblPesquisar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPesquisar.Location = new Point(25, 23);
            lblPesquisar.Name = "lblPesquisar";
            lblPesquisar.Size = new Size(159, 17);
            lblPesquisar.TabIndex = 13;
            lblPesquisar.Text = "Pesquisar por nome:";
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(190, 18);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(295, 27);
            txtPesquisar.TabIndex = 12;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Font = new Font("Segoe UI", 7F);
            btnAdicionar.Location = new Point(25, 364);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(120, 26);
            btnAdicionar.TabIndex = 11;
            btnAdicionar.Text = "Novo cliente";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(539, 371);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(87, 35);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.HotTrack;
            btnEditar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(661, 373);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(163, 33);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar Cliente";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // ListaClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 468);
            Controls.Add(panel1);
            Name = "ListaClientes";
            Text = "ListaClientes";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ListView lvwClientes;
        private Label lblPesquisar;
        private TextBox txtPesquisar;
        private Button btnAdicionar;
        private Button btnExcluir;
        private Button btnEditar;
    }
}