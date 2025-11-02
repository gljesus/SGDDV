using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trabalho;

namespace Trabalho
{
    public partial class Sistema : Form
    {                                                          //FINAL
        private static Sistema _instance;
        private Usuario usuarioLogado;
        public Usuario UsuarioLogado => usuarioLogado;
        private Credencial _credencial;


        public static Credencial CredencialDoUsuarioLogado
        {
            get
            {
                // Retorna a credencial da instância única (Singleton).
                return _instance?._credencial;
            }
        }

        private Sistema(Usuario usuario)
        {
            InitializeComponent();


            Text = "Sistema [v0.1] / " + usuario.Nome;
            mnuCadastro.Enabled = usuario.Credencial.Gerente;
            usuarioLogado = usuario;
            _credencial = usuarioLogado.Credencial;

            ConfigurarAcessos();

        }


            private void ConfigurarAcessos()
        {
            
            bool ehGerente = _credencial.Gerente;
            bool ehVendedor = _credencial.Vendedor;
            bool ehOperadorCaixa = _credencial.OperadorCaixa;

            
            if (usuarioLogado.Nome.ToLower() == "admin")
            {
                ehOperadorCaixa = true;
                ehVendedor = false;
                ehGerente = true;
            }

           

            // MENU PAGAMENTO 
            if (mnuPagamento != null)
            {
                // QUEM PODE USAR: Apenas Caixa e Gerente
                bool podeInteragir = ehOperadorCaixa || ehGerente;

                // QUEM PODE VER: Vendedor também pode ver (embora não possa usar)
                // Ou simplesmente defina como 'true' se todos devem ver.
                bool podeVer = ehOperadorCaixa || ehGerente || ehVendedor;

                mnuPagamento.Enabled = podeInteragir; // Ativa/Desativa
                mnuPagamento.Visible = podeVer;       // Mostra/Esconde
            }

            // MENU CADASTRO 
            if (mnuCadastro != null)
            {
                mnuCadastro.Enabled = ehGerente;
                // Geralmente cadastro só gerente vê, então podemos manter Visible igual Enabled
                // ou deixar sempre visivel e só desabilitado.
            }

            // MENU VENDAS
            if (mnuVendas != null)
            {
                // Se o Caixa não faz venda, ele não entra aqui
                mnuVendas.Enabled = ehVendedor || ehGerente;
            }
        }

        public static Sistema GetInstance(Usuario usuario)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new Sistema(usuario);
            }
            return _instance;
        }


        private void Sistema_Load(object sender, EventArgs e)
        {
            if (usuarioLogado != null && usuarioLogado.Credencial != null)
            {
                toolStripStatusLabel1.Text = "Último Acesso | " + usuarioLogado.Credencial.UltimoAcesso.ToString("dd/MM/yyyy HH:mm:ss");
            }



        }

        private void mnuArquivoSair_Click(object sender, EventArgs e)
        {
            _credencial.UltimoAcesso = DateTime.Now;

            CredencialRepository.SaveOrUpdate(_credencial);

            this.Close();


            Login.GetInstance().Show();


        }

        private void Sistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            _credencial.UltimoAcesso = DateTime.Now;

            CredencialRepository.SaveOrUpdate(_credencial);


            Login.GetInstance().Show();
        }

        #region clicks vazios

        private void mnuCadastroUsuario_Click(object sender, EventArgs e)
        {

        }

        private void mnuRelatorioUsuario_Click(object sender, EventArgs e)
        {

        }



        private void mnuAjudaSobre_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        #endregion

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {

            foreach (Form f in MdiChildren)
            {
                if (f is Sobre)
                {
                    f.Close();
                    break;
                }
            }


            Sobre telaSobre = new Sobre();


            telaSobre.MdiParent = this;


            telaSobre.Show();

        }

        private void mnuCadastroCliente_Click(object sender, EventArgs e)
        {



            foreach (Form f in MdiChildren)
            {
                if (f is CadastroCliente)
                {
                    f.Close();
                    break;
                }
            }


            CadastroCliente frm = new CadastroCliente();
            frm.MdiParent = this;
            frm.Show();

        }

        private void mnuCategoria_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is AdicionarCategoria)
                {
                    f.Close();
                    break;
                }
            }


            AdicionarCategoria frm = new AdicionarCategoria();
            frm.MdiParent = this;
            frm.Show();

        }

        private void mnuProduto_Click(object sender, EventArgs e)
        {

        }

        private void mnuCadastroUsuario_Click_1(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CadastroFuncionário)
                {
                    f.Close();
                    break;
                }
            }
            CadastroFuncionário frm = new CadastroFuncionário();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuUsuarioRelatorio_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is ListaFuncionários)
                {
                    f.Close();
                    break;
                }
            }
            ListaFuncionários frm = new ListaFuncionários();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuCadastroProduto_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CadastroProduto)
                {
                    f.Close();
                    break;
                }
            }


            CadastroProduto frm = new CadastroProduto();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuCadastroRelatorio_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is ListaProdutos)
                {
                    f.Close();
                    break;
                }
            }


            ListaProdutos frm = new ListaProdutos();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuArquivo_Click(object sender, EventArgs e)
        {

        }

        private void mnuCadastro_Click(object sender, EventArgs e)
        {

        }

        private void mnuVendas_Click(object sender, EventArgs e)
        {
            BuscarCliente formListaCliente = BuscarCliente.GetInstance();


            formListaCliente.Show();
        }

        private void relatórioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var formRelatorio = new RelatorioVenda())
            {
                formRelatorio.ShowDialog();
            }
        }

        private void históricoESituaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new RelatorioClientes())
            {
                form.ShowDialog();
            }
        }

        private void quitarDividaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new QuitarDivida())
            {
                form.ShowDialog();
            }
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {

            foreach (Form f in MdiChildren)
            {
                if (f is ListaCategoria)
                {
                    f.Focus();
                    return;
                }
            }


            ListaCategoria frm = new ListaCategoria();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuCadastroCliente_Click_1(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is ListaClientes)
                {
                    f.Focus();
                    return;
                }
            }

            ListaClientes frm = new ListaClientes();
            frm.MdiParent = this;
            frm.Show();
        }

        private void cadastrarCategoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is AdicionarCategoria)
                {
                    f.Focus();
                    return;
                }
            }

            AdicionarCategoria frm = new AdicionarCategoria();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuCadastroClientes_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CadastroCliente)
                {
                    f.Focus();
                    return;
                }
            }

            CadastroCliente frm = new CadastroCliente();
            frm.MdiParent = this;
            frm.Show();
        }

        private void janelasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CadastroFuncionário)
                {
                    f.Close();
                    break;
                }
            }
            CadastroFuncionário frm = new CadastroFuncionário();
            frm.MdiParent = this;
            frm.Show();
        }

        private void relátorioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is ListaFuncionários)
                {
                    f.Close();
                    break;
                }
            }
            ListaFuncionários frm = new ListaFuncionários();
            frm.MdiParent = this;
            frm.Show();
        }

        private void cadastroToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CadastroCliente)
                {
                    f.Focus();
                    return;
                }
            }

            CadastroCliente frm = new CadastroCliente();
            frm.MdiParent = this;
            frm.Show();
        }

        private void relátorioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is ListaClientes)
                {
                    f.Focus();
                    return;
                }
            }

            ListaClientes frm = new ListaClientes();
            frm.MdiParent = this;
            frm.Show();
        }

        private void clientesInadimplentesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is ListaInadimplentes)
                {
                    f.Focus(); // Traz para frente se já estiver aberta
                    return;
                }
            }


            ListaInadimplentes frm = new ListaInadimplentes();
            frm.MdiParent = this;
            frm.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

    

