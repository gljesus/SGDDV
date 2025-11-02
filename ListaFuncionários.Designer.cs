namespace Trabalho
{
    partial class ListaFuncionários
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListaFuncionários));
            btnEditar = new Button();
            btnNovoFuncionario = new Button();
            btnExcluir = new Button();
            panel2 = new Panel();
            lblPesquisar = new Label();
            txtPesquisar = new TextBox();
            lvwUsuarios = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.HotTrack;
            btnEditar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(823, 388);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(163, 33);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar Funcionário";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnNovoFuncionario
            // 
            btnNovoFuncionario.Font = new Font("Segoe UI", 7F);
            btnNovoFuncionario.Location = new Point(3, 388);
            btnNovoFuncionario.Name = "btnNovoFuncionario";
            btnNovoFuncionario.Size = new Size(120, 26);
            btnNovoFuncionario.TabIndex = 3;
            btnNovoFuncionario.Text = "Novo funcionário";
            btnNovoFuncionario.UseVisualStyleBackColor = true;
            btnNovoFuncionario.Click += btnNovoFuncionario_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(730, 388);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(87, 35);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblPesquisar);
            panel2.Controls.Add(txtPesquisar);
            panel2.Controls.Add(btnNovoFuncionario);
            panel2.Controls.Add(btnEditar);
            panel2.Controls.Add(btnExcluir);
            panel2.Controls.Add(lvwUsuarios);
            panel2.Location = new Point(11, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(1047, 437);
            panel2.TabIndex = 3;
            // 
            // lblPesquisar
            // 
            lblPesquisar.AutoSize = true;
            lblPesquisar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPesquisar.Location = new Point(3, 35);
            lblPesquisar.Name = "lblPesquisar";
            lblPesquisar.Size = new Size(159, 17);
            lblPesquisar.TabIndex = 7;
            lblPesquisar.Text = "Pesquisar por nome:";
            lblPesquisar.TextChanged += lblPesquisar_TextChanged;
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(168, 30);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(295, 27);
            txtPesquisar.TabIndex = 6;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            // 
            // lvwUsuarios
            // 
            lvwUsuarios.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvwUsuarios.FullRowSelect = true;
            lvwUsuarios.GridLines = true;
            lvwUsuarios.Location = new Point(3, 66);
            lvwUsuarios.Name = "lvwUsuarios";
            lvwUsuarios.Size = new Size(983, 316);
            lvwUsuarios.TabIndex = 0;
            lvwUsuarios.UseCompatibleStateImageBehavior = false;
            lvwUsuarios.View = View.Details;
            lvwUsuarios.SelectedIndexChanged += lvwUsuarios_SelectedIndexChanged;
            lvwUsuarios.DoubleClick += lvwUsuarios_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Nome";
            columnHeader1.Width = 250;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Telefone";
            columnHeader2.Width = 180;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Email";
            columnHeader3.Width = 250;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Perfil";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Ultimo Acesso";
            columnHeader5.Width = 200;
            // 
            // ListaFuncionários
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 461);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "ListaFuncionários";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ListaFuncionários";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstUsuarios;
        private Button btnEditar;
        private Label lblEditar;
        private Panel panel2;
        private ListView lvwUsuarios;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Button btnExcluir;
        private Button btnNovoFuncionario;
        private Label lblPesquisar;
        private TextBox txtPesquisar;
    }
}