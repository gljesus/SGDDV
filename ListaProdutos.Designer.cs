namespace Trabalho
{
    partial class ListaProdutos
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
            chkEstoqueBaixo = new CheckBox();
            lblPesquisar = new Label();
            btnNovoProduto = new Button();
            txtPesquisar = new TextBox();
            btnExcluir = new Button();
            btnEditar = new Button();
            lvwProdutos = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(chkEstoqueBaixo);
            panel1.Controls.Add(lblPesquisar);
            panel1.Controls.Add(btnNovoProduto);
            panel1.Controls.Add(txtPesquisar);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(btnEditar);
            panel1.Controls.Add(lvwProdutos);
            panel1.Location = new Point(11, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(910, 553);
            panel1.TabIndex = 0;
            // 
            // chkEstoqueBaixo
            // 
            chkEstoqueBaixo.AutoSize = true;
            chkEstoqueBaixo.Font = new Font("Segoe UI", 7F);
            chkEstoqueBaixo.Location = new Point(145, 505);
            chkEstoqueBaixo.Name = "chkEstoqueBaixo";
            chkEstoqueBaixo.Size = new Size(102, 19);
            chkEstoqueBaixo.TabIndex = 8;
            chkEstoqueBaixo.Text = "Estoque baixo";
            chkEstoqueBaixo.UseVisualStyleBackColor = true;
            // 
            // lblPesquisar
            // 
            lblPesquisar.AutoSize = true;
            lblPesquisar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPesquisar.Location = new Point(41, 31);
            lblPesquisar.Name = "lblPesquisar";
            lblPesquisar.Size = new Size(159, 17);
            lblPesquisar.TabIndex = 7;
            lblPesquisar.Text = "Pesquisar por nome:";
            // 
            // btnNovoProduto
            // 
            btnNovoProduto.Font = new Font("Segoe UI", 7F);
            btnNovoProduto.Location = new Point(38, 501);
            btnNovoProduto.Name = "btnNovoProduto";
            btnNovoProduto.Size = new Size(101, 25);
            btnNovoProduto.TabIndex = 3;
            btnNovoProduto.Text = "Novo produto";
            btnNovoProduto.UseVisualStyleBackColor = true;
            btnNovoProduto.Click += btnNovoProduto_Click;
            // 
            // txtPesquisar
            // 
            txtPesquisar.Location = new Point(206, 26);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(295, 27);
            txtPesquisar.TabIndex = 6;
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Red;
            btnExcluir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(593, 501);
            btnExcluir.Margin = new Padding(3, 4, 3, 4);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(96, 40);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.HotTrack;
            btnEditar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(709, 501);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(168, 40);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar produto";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // lvwProdutos
            // 
            lvwProdutos.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            lvwProdutos.FullRowSelect = true;
            lvwProdutos.GridLines = true;
            lvwProdutos.Location = new Point(38, 59);
            lvwProdutos.MultiSelect = false;
            lvwProdutos.Name = "lvwProdutos";
            lvwProdutos.Size = new Size(839, 435);
            lvwProdutos.TabIndex = 0;
            lvwProdutos.UseCompatibleStateImageBehavior = false;
            lvwProdutos.View = View.Details;
            lvwProdutos.DoubleClick += lvwProdutos_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Código";
            columnHeader1.Width = 105;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Nome";
            columnHeader2.Width = 110;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Categoria";
            columnHeader3.Width = 130;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Preço";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Estoque";
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Estoque Minímo";
            columnHeader6.Width = 130;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Estado";
            columnHeader7.Width = 160;
            // 
            // ListaProdutos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(936, 577);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "ListaProdutos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ListaProdutos";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ListView lvwProdutos;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnNovoProduto;
        private Label lblPesquisar;
        private TextBox txtPesquisar;
        private CheckBox chkEstoqueBaixo;
    }
}