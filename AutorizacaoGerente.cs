using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho
{
    public partial class AutorizacaoGerente : Form
    {

        public bool Autorizado { get; private set; } = false;
        public AutorizacaoGerente()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Autorizado = false;
            this.Close();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                lblAviso.Visible = true; // Mostra o aviso vermelho

                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                    txtUsuario.Focus();
                else
                    txtSenha.Focus();

                return; // Para o código aqui
            }

            // 2. Lógica de Autenticação
            try
            {
                string usuarioDigitado = txtUsuario.Text.Trim();
                string senhaDigitada = txtSenha.Text;

                string senhaCriptografada = Credencial.ComputeSHA256(senhaDigitada, Credencial.SALT);
                List<Credencial> listaCredenciais = CredencialRepository.FindAllWithUsuario();

                Credencial credencialEncontrada = listaCredenciais
                    .FirstOrDefault(c => c.Nome == usuarioDigitado && c.Senha == senhaCriptografada);

                if (credencialEncontrada != null)
                {
                    if (credencialEncontrada.Perfil == Perfil.GERENTE || credencialEncontrada.Gerente == true)
                    {
                        Autorizado = true;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show($"O usuário '{credencialEncontrada.Nome}' não tem permissão de GERENTE.",
                                        "Sem Permissão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Autorizado = false;
                    }
                }
                else
                {
                    lblAviso.Visible = true; // Mostra aviso se errar senha também
                    lblAviso.Text = "Usuário ou senha incorretos"; // Opcional: mudar texto
                    txtSenha.Clear();
                    txtSenha.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao verificar credenciais: " + ex.Message);
            }
        }
        private bool VerificarSeEGerente(string user, string pass)
        {
            // EXEMPLO:
            // return Conexao.VerificarLogin(user, pass, "Gerente");

            // Para teste rápido (apague isso depois e use o banco):
            if (user == "admin" && pass == "123") return true;
            return false;
        }

        private void AutorizacaoGerente_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void txtUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            lblAviso.Visible = false; // Esconde o aviso ao digitar

            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
                txtSenha.SelectAll();
            }
        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            lblAviso.Visible = false; // Esconde o aviso ao digitar

            if (e.KeyCode == Keys.Enter)
            {
                btnConfirmar_Click(sender, e); // Chama o botão confirmar
            }
        }
    }
}

