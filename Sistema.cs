using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrabalhoGgM
{
    public partial class Sistema : Form
    {
        private static Sistema _instance;
        private Usuario usuarioLogado;

        private Sistema(Usuario usuario)
        {
            InitializeComponent();

            Text = "Sistema [v0.1] / " + usuario.Nome;
            mnuCadastro.Enabled = usuario.Credencial.Gerente;
            usuarioLogado = usuario;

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

        }

        private void mnuArquivoSair_Click(object sender, EventArgs e)
        {
            Close();
            Login.GetInstance();

        }

        private void Sistema_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login.GetInstance().Show();
        }

        private void mnuCadastroUsuario_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is CadastroUsuario)
                {
                    f.Close();
                    break;
                }
            }
            CadastroUsuario frm = new CadastroUsuario();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuRelatorioUsuario_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
            {
                if (f is FormRelatorioUsuarios)
                {
                    f.Close();
                    break;
                }
            }
            FormRelatorioUsuarios frm = new FormRelatorioUsuarios();
            frm.MdiParent = this;
            frm.Show();
        }

    

        private void mnuAjudaSobre_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {
            if (usuarioLogado != null && usuarioLogado.Credencial != null)
            {
                toolStripStatusLabel1.Text = "Último Acesso | " + usuarioLogado.Credencial.UltimoAcesso.ToString("dd/MM/yyyy HH:mm:ss");
            }
        }
    }
}
