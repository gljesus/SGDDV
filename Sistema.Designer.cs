namespace Trabalho
{
    partial class Sistema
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sistema));
            menuStrip1 = new MenuStrip();
            mnuArquivo = new ToolStripMenuItem();
            mnuArquivoSair = new ToolStripMenuItem();
            mnuCadastro = new ToolStripMenuItem();
            mnuUsuarios = new ToolStripMenuItem();
            funcionáriosToolStripMenuItem = new ToolStripMenuItem();
            cadastroToolStripMenuItem = new ToolStripMenuItem();
            relátorioToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem2 = new ToolStripMenuItem();
            cadastroToolStripMenuItem1 = new ToolStripMenuItem();
            relátorioToolStripMenuItem1 = new ToolStripMenuItem();
            mnuProduto = new ToolStripMenuItem();
            mnuCadastroProduto = new ToolStripMenuItem();
            mnuCadastroRelatorio = new ToolStripMenuItem();
            categoriasToolStripMenuItem = new ToolStripMenuItem();
            janelasToolStripMenuItem = new ToolStripMenuItem();
            mnuVendas = new ToolStripMenuItem();
            relatórioToolStripMenuItem = new ToolStripMenuItem();
            mnuPagamento = new ToolStripMenuItem();
            mnuQuitarDivida = new ToolStripMenuItem();
            mnuHS = new ToolStripMenuItem();
            mnuClientesIN = new ToolStripMenuItem();
            mnuAjuda = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            lblUltimoAcesso = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            fontDialog1 = new FontDialog();
            menuStrip1.SuspendLayout();
            lblUltimoAcesso.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuArquivo, mnuCadastro, janelasToolStripMenuItem, mnuPagamento, mnuAjuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 5, 0, 11);
            menuStrip1.Size = new Size(1312, 41);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuArquivo
            // 
            mnuArquivo.DropDownItems.AddRange(new ToolStripItem[] { mnuArquivoSair });
            mnuArquivo.Font = new Font("Arial Rounded MT Bold", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mnuArquivo.Image = (Image)resources.GetObject("mnuArquivo.Image");
            mnuArquivo.Name = "mnuArquivo";
            mnuArquivo.Size = new Size(113, 25);
            mnuArquivo.Text = "&Arquivo";
            mnuArquivo.Click += mnuArquivo_Click;
            // 
            // mnuArquivoSair
            // 
            mnuArquivoSair.Image = (Image)resources.GetObject("mnuArquivoSair.Image");
            mnuArquivoSair.Name = "mnuArquivoSair";
            mnuArquivoSair.Size = new Size(130, 26);
            mnuArquivoSair.Text = "Sair";
            mnuArquivoSair.Click += mnuArquivoSair_Click;
            // 
            // mnuCadastro
            // 
            mnuCadastro.BackColor = Color.White;
            mnuCadastro.DropDownItems.AddRange(new ToolStripItem[] { mnuUsuarios, mnuProduto });
            mnuCadastro.Font = new Font("Arial Rounded MT Bold", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mnuCadastro.Image = (Image)resources.GetObject("mnuCadastro.Image");
            mnuCadastro.Name = "mnuCadastro";
            mnuCadastro.Size = new Size(116, 25);
            mnuCadastro.Text = "&Gerente";
            mnuCadastro.Click += mnuCadastro_Click;
            // 
            // mnuUsuarios
            // 
            mnuUsuarios.DropDownItems.AddRange(new ToolStripItem[] { funcionáriosToolStripMenuItem, clientesToolStripMenuItem2 });
            mnuUsuarios.Image = (Image)resources.GetObject("mnuUsuarios.Image");
            mnuUsuarios.Name = "mnuUsuarios";
            mnuUsuarios.Size = new Size(174, 26);
            mnuUsuarios.Text = "&Usuários";
            mnuUsuarios.Click += mnuCadastroUsuario_Click;
            // 
            // funcionáriosToolStripMenuItem
            // 
            funcionáriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cadastroToolStripMenuItem, relátorioToolStripMenuItem });
            funcionáriosToolStripMenuItem.Name = "funcionáriosToolStripMenuItem";
            funcionáriosToolStripMenuItem.Size = new Size(210, 26);
            funcionáriosToolStripMenuItem.Text = "Funcionários";
            // 
            // cadastroToolStripMenuItem
            // 
            cadastroToolStripMenuItem.Image = (Image)resources.GetObject("cadastroToolStripMenuItem.Image");
            cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            cadastroToolStripMenuItem.Size = new Size(175, 26);
            cadastroToolStripMenuItem.Text = "Cadastro";
            cadastroToolStripMenuItem.Click += cadastroToolStripMenuItem_Click;
            // 
            // relátorioToolStripMenuItem
            // 
            relátorioToolStripMenuItem.Image = (Image)resources.GetObject("relátorioToolStripMenuItem.Image");
            relátorioToolStripMenuItem.Name = "relátorioToolStripMenuItem";
            relátorioToolStripMenuItem.Size = new Size(175, 26);
            relátorioToolStripMenuItem.Text = "Relátorio";
            relátorioToolStripMenuItem.Click += relátorioToolStripMenuItem_Click;
            // 
            // clientesToolStripMenuItem2
            // 
            clientesToolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { cadastroToolStripMenuItem1, relátorioToolStripMenuItem1 });
            clientesToolStripMenuItem2.Name = "clientesToolStripMenuItem2";
            clientesToolStripMenuItem2.Size = new Size(210, 26);
            clientesToolStripMenuItem2.Text = "Clientes";
            // 
            // cadastroToolStripMenuItem1
            // 
            cadastroToolStripMenuItem1.Image = (Image)resources.GetObject("cadastroToolStripMenuItem1.Image");
            cadastroToolStripMenuItem1.Name = "cadastroToolStripMenuItem1";
            cadastroToolStripMenuItem1.Size = new Size(175, 26);
            cadastroToolStripMenuItem1.Text = "Cadastro";
            cadastroToolStripMenuItem1.Click += cadastroToolStripMenuItem1_Click;
            // 
            // relátorioToolStripMenuItem1
            // 
            relátorioToolStripMenuItem1.Image = (Image)resources.GetObject("relátorioToolStripMenuItem1.Image");
            relátorioToolStripMenuItem1.Name = "relátorioToolStripMenuItem1";
            relátorioToolStripMenuItem1.Size = new Size(175, 26);
            relátorioToolStripMenuItem1.Text = "Relátorio";
            relátorioToolStripMenuItem1.Click += relátorioToolStripMenuItem1_Click;
            // 
            // mnuProduto
            // 
            mnuProduto.DropDownItems.AddRange(new ToolStripItem[] { mnuCadastroProduto, mnuCadastroRelatorio, categoriasToolStripMenuItem });
            mnuProduto.Image = (Image)resources.GetObject("mnuProduto.Image");
            mnuProduto.Name = "mnuProduto";
            mnuProduto.Size = new Size(174, 26);
            mnuProduto.Text = "&Produtos";
            mnuProduto.Click += mnuProduto_Click;
            // 
            // mnuCadastroProduto
            // 
            mnuCadastroProduto.Image = (Image)resources.GetObject("mnuCadastroProduto.Image");
            mnuCadastroProduto.Name = "mnuCadastroProduto";
            mnuCadastroProduto.Size = new Size(191, 26);
            mnuCadastroProduto.Text = "&Cadastro";
            mnuCadastroProduto.Click += mnuCadastroProduto_Click;
            // 
            // mnuCadastroRelatorio
            // 
            mnuCadastroRelatorio.Image = (Image)resources.GetObject("mnuCadastroRelatorio.Image");
            mnuCadastroRelatorio.Name = "mnuCadastroRelatorio";
            mnuCadastroRelatorio.Size = new Size(191, 26);
            mnuCadastroRelatorio.Text = "&Relátorio";
            mnuCadastroRelatorio.Click += mnuCadastroRelatorio_Click;
            // 
            // categoriasToolStripMenuItem
            // 
            categoriasToolStripMenuItem.Image = (Image)resources.GetObject("categoriasToolStripMenuItem.Image");
            categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            categoriasToolStripMenuItem.Size = new Size(191, 26);
            categoriasToolStripMenuItem.Text = "Categorias";
            categoriasToolStripMenuItem.Click += categoriasToolStripMenuItem_Click;
            // 
            // janelasToolStripMenuItem
            // 
            janelasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuVendas, relatórioToolStripMenuItem });
            janelasToolStripMenuItem.Font = new Font("Arial Rounded MT Bold", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            janelasToolStripMenuItem.Image = (Image)resources.GetObject("janelasToolStripMenuItem.Image");
            janelasToolStripMenuItem.Name = "janelasToolStripMenuItem";
            janelasToolStripMenuItem.Size = new Size(110, 25);
            janelasToolStripMenuItem.Text = "&Vendas";
            janelasToolStripMenuItem.Click += janelasToolStripMenuItem_Click;
            // 
            // mnuVendas
            // 
            mnuVendas.Image = (Image)resources.GetObject("mnuVendas.Image");
            mnuVendas.Name = "mnuVendas";
            mnuVendas.Size = new Size(175, 26);
            mnuVendas.Text = "Caixa";
            mnuVendas.Click += mnuVendas_Click;
            // 
            // relatórioToolStripMenuItem
            // 
            relatórioToolStripMenuItem.Image = (Image)resources.GetObject("relatórioToolStripMenuItem.Image");
            relatórioToolStripMenuItem.Name = "relatórioToolStripMenuItem";
            relatórioToolStripMenuItem.Size = new Size(175, 26);
            relatórioToolStripMenuItem.Text = "Relátorio";
            relatórioToolStripMenuItem.Click += relatórioToolStripMenuItem_Click;
            // 
            // mnuPagamento
            // 
            mnuPagamento.DropDownItems.AddRange(new ToolStripItem[] { mnuQuitarDivida, mnuHS, mnuClientesIN });
            mnuPagamento.Font = new Font("Arial Rounded MT Bold", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mnuPagamento.Image = (Image)resources.GetObject("mnuPagamento.Image");
            mnuPagamento.Name = "mnuPagamento";
            mnuPagamento.Size = new Size(144, 25);
            mnuPagamento.Text = "&Pagamento";
            mnuPagamento.Click += clientesToolStripMenuItem_Click;
            // 
            // mnuQuitarDivida
            // 
            mnuQuitarDivida.Image = (Image)resources.GetObject("mnuQuitarDivida.Image");
            mnuQuitarDivida.Name = "mnuQuitarDivida";
            mnuQuitarDivida.Size = new Size(296, 26);
            mnuQuitarDivida.Text = "Quitar Divida";
            mnuQuitarDivida.Click += quitarDividaToolStripMenuItem_Click;
            // 
            // mnuHS
            // 
            mnuHS.Image = (Image)resources.GetObject("mnuHS.Image");
            mnuHS.Name = "mnuHS";
            mnuHS.Size = new Size(296, 26);
            mnuHS.Text = "Histórico e Situação";
            mnuHS.Click += históricoESituaçãoToolStripMenuItem_Click;
            // 
            // mnuClientesIN
            // 
            mnuClientesIN.Image = (Image)resources.GetObject("mnuClientesIN.Image");
            mnuClientesIN.Name = "mnuClientesIN";
            mnuClientesIN.Size = new Size(296, 26);
            mnuClientesIN.Text = "Clientes Inadimplentes";
            mnuClientesIN.Click += clientesInadimplentesToolStripMenuItem_Click;
            // 
            // mnuAjuda
            // 
            mnuAjuda.DropDownItems.AddRange(new ToolStripItem[] { sobreToolStripMenuItem });
            mnuAjuda.Font = new Font("Arial Rounded MT Bold", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mnuAjuda.Image = (Image)resources.GetObject("mnuAjuda.Image");
            mnuAjuda.Name = "mnuAjuda";
            mnuAjuda.Size = new Size(95, 25);
            mnuAjuda.Text = "A&juda";
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(147, 26);
            sobreToolStripMenuItem.Text = "&Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // lblUltimoAcesso
            // 
            lblUltimoAcesso.ImageScalingSize = new Size(20, 20);
            lblUltimoAcesso.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            lblUltimoAcesso.Location = new Point(0, 654);
            lblUltimoAcesso.Name = "lblUltimoAcesso";
            lblUltimoAcesso.Padding = new Padding(1, 0, 16, 0);
            lblUltimoAcesso.Size = new Size(1312, 26);
            lblUltimoAcesso.TabIndex = 2;
            lblUltimoAcesso.Text = "Visualizar Ultimo Acesso";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(171, 20);
            toolStripStatusLabel1.Text = "Visualizar Ultimo Acesso";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // Sistema
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1312, 680);
            Controls.Add(lblUltimoAcesso);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Sistema";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema";
            WindowState = FormWindowState.Maximized;
            FormClosing += Sistema_FormClosing;
            Load += Sistema_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            lblUltimoAcesso.ResumeLayout(false);
            lblUltimoAcesso.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuArquivo;
        private ToolStripMenuItem mnuArquivoSair;
        private ToolStripMenuItem mnuCadastro;
        private ToolStripMenuItem mnuUsuarios;
        private ToolStripMenuItem mnuAjuda;
        private StatusStrip lblUltimoAcesso;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private ToolStripMenuItem mnuProduto;
        private FontDialog fontDialog1;
        private ToolStripMenuItem mnuCadastroProduto;
        private ToolStripMenuItem mnuCadastroRelatorio;
        private ToolStripMenuItem janelasToolStripMenuItem;
        private ToolStripMenuItem mnuVendas;
        private ToolStripMenuItem relatórioToolStripMenuItem;
        private ToolStripMenuItem mnuPagamento;
        private ToolStripMenuItem mnuHS;
        private ToolStripMenuItem mnuQuitarDivida;
        private ToolStripMenuItem categoriasToolStripMenuItem;
        private ToolStripMenuItem cadastrarCategoriaToolStripMenuItem;
        private ToolStripMenuItem funcionáriosToolStripMenuItem;
        private ToolStripMenuItem cadastroToolStripMenuItem;
        private ToolStripMenuItem relátorioToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem2;
        private ToolStripMenuItem cadastroToolStripMenuItem1;
        private ToolStripMenuItem relátorioToolStripMenuItem1;
        private ToolStripMenuItem mnuClientesIN;
    }
}