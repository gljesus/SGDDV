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
    public partial class CadastroUsuario : Form
    {
        public CadastroUsuario()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void LimparCampos()
        {
            // Limpa todos os campos de texto
            txtNome.Clear();
            txtEmail.Clear();
            mskTelefone.Clear();
            txtNomeUsuario.Clear();
            txtSenha.Clear();

            // Desmarca o CheckBox
            chkGerente.Checked = false;

            // Opcional: foca no primeiro campo (Nome) para o próximo cadastro
            txtNome.Focus();
        }

        private void txtNomeUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtNome.Focus();
            }

        }

        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
            }
        }

        private void txtEmail_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                mskTelefone.Focus();
            }
        }

        private void btnSalvarUsuario_Click(object sender, EventArgs e)
        {

            lblUsuarioSalvo.Visible = false;
            lblErro.Visible = false;



            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                !mskTelefone.MaskCompleted || // Verifica se a máscara foi preenchida
                string.IsNullOrWhiteSpace(txtNomeUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                lblErro.Text = "Os campos são obrigatórios.";
                // Se algum campo estiver vazio, mostra o erro e para a execução
                lblErro.Visible = true;
                return; // Sai do método; não salva
            }

            if (UsuarioRepository.UsuarioExiste(txtNomeUsuario.Text))
            {
                // Mostra o erro de usuário existente e para
                lblErro.Text = "Nome de usuário já existente."; // A mensagem que você queria
                lblErro.Visible = true;
                txtNomeUsuario.Focus(); // Foca no campo problemático
                txtNomeUsuario.SelectAll();
                return; // Sai do método; não salva
            }

            Credencial credencial = new Credencial();
            credencial.Nome = txtNomeUsuario.Text;
            credencial.Senha = txtSenha.Text;
            credencial.Gerente = chkGerente.Checked;

            Usuario usuario = new Usuario();
            usuario.Nome = txtNome.Text;
            usuario.Email = txtEmail.Text;
            usuario.Telefone = mskTelefone.Text;
            usuario.Credencial = credencial;

            UsuarioRepository.SaveOrUpdate(usuario);

            lblUsuarioSalvo.Visible = true;

            LimparCampos();

        }

        private void msktelefone_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtNomeUsuario.Focus();

            }
        }

        private void txtNomeUsuario_TextChanged(object sender, EventArgs e)
        {
            {
                if (lblErro.Visible)
                {
                    lblErro.Visible = false;
                }
            }
        }

        private void lblAlertaUsuario_Click(object sender, EventArgs e)
        {

        }

        private void lblErro_Click(object sender, EventArgs e)
        {

        }
    }
}

