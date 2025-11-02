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
    public partial class CadastroFuncionário : Form
    {
        public CadastroFuncionário()
        {
            InitializeComponent();

        }

        #region Construtor e Métodos Principais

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
            cmbPerfil.SelectedIndex = -1;

            lblErro.Visible = false;
            lblErroEmail.Visible = false;
            lblErroCampos.Visible = false;
            lblUsuarioSalvo.Visible = false;


            if (lblErroTelefone != null) lblErroTelefone.Visible = false;

            txtNome.Focus();
        }

        #endregion

        #region KeyUps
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

        #endregion

        // --- Lógica principal do código -- \\

        private void btnSalvarUsuario_Click(object sender, EventArgs e)
        {

            lblUsuarioSalvo.Visible = false;
            lblErro.Visible = false;
            lblErroEmail.Visible = false;
            lblErroCampos.Visible = false;
            lblErroTelefone.Visible = false;


            // Validação dos campos vazios
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                !mskTelefone.MaskCompleted ||
                string.IsNullOrWhiteSpace(txtNomeUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                lblErroCampos.Visible = true;
                return;
            }

            bool temErroDeValidacao = false;

            // Verifica se usuário já existe
            if (UsuarioRepository.UsuarioExiste(txtNomeUsuario.Text))
            {
                lblErro.Visible = true;
                txtNomeUsuario.Focus();
                txtNomeUsuario.SelectAll();
                temErroDeValidacao = true;
            }

            // Verifica se email já existe
            if (UsuarioRepository.EmailExiste(txtEmail.Text))
            {
                lblErroEmail.Visible = true;
                temErroDeValidacao = true;

                if (!lblErro.Visible)
                {
                    txtEmail.Focus();
                    txtEmail.SelectAll();
                }
            }

            if (UsuarioRepository.TelefoneExiste(mskTelefone.Text))
            {
                lblErroTelefone.Visible = true;
                temErroDeValidacao = true;

                // Lógica de foco: Só foca se os anteriores não tiverem erro
                if (!lblErro.Visible && !lblErroEmail.Visible)
                {
                    mskTelefone.Focus();
                }
            }

            if (temErroDeValidacao)
            {
                return;
            }

            // --- CRIAÇÃO DA CREDENCIAL (AQUI MUDOU) ---
            Credencial credencial = new Credencial();
            credencial.Nome = txtNomeUsuario.Text;
            credencial.Senha = txtSenha.Text;

            // 1. Zeramos todos os cargos por segurança
            credencial.Gerente = false;
            credencial.Vendedor = false;
            credencial.OperadorCaixa = false;

            // 2. Lemos o que está escrito na ComboBox (ATENÇÃO AO NOME DO COMPONENTE)
            // Se o nome da sua caixa não for cmbPerfil, troque por comboBox1 ou o nome correto.
            string perfilSelecionado = cmbPerfil.Text;

            if (perfilSelecionado == "Gerente")
            {
                credencial.Gerente = true;
            }
            else if (perfilSelecionado == "Vendedor")
            {
                credencial.Vendedor = true;
            }
            // Verifique se na lista você escreveu "Operador de Caixa" ou "Op. Caixa" e ajuste abaixo
            else if (perfilSelecionado == "Operador de Caixa")
            {
                credencial.OperadorCaixa = true;
            }
            // ------------------------------------------

            Usuario usuario;

            if (credencial.Vendedor)
            {
                // Se for vendedor, cria um objeto Vendedor
                usuario = new Vendedor()
                {
                    // Como não tem campo de matrícula na tela, geramos uma aleatória ou sequencial
                    Matricula = (uint)new Random().Next(1000, 9999)
                };
            }
            else
            {
                // Se for Gerente ou outro, cria Usuario comum
                usuario = new Usuario();
            }
            usuario.Nome = txtNome.Text;
            usuario.Email = txtEmail.Text;
            usuario.Telefone = mskTelefone.Text;
            usuario.Credencial = credencial;

            UsuarioRepository.SaveOrUpdate(usuario);

            LimparCampos();
            lblUsuarioSalvo.Visible = true;

        }

        // ---------------------- Key up -----------------------------
        private void msktelefone_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtNomeUsuario.Focus();

            }
        }
        // ------------------------------------------------------------------

        #region TxtChanged

        private void txtNomeUsuario_TextChanged(object sender, EventArgs e)
        {
            if (lblUsuarioSalvo.Visible)
            {
                lblUsuarioSalvo.Visible = false;
            }



            if (lblErro.Visible)
            {
                lblErro.Visible = false;
            }

            // Também limpa o erro "Campos Obrigatórios" (o novo lblErroCampos)
            if (lblErroCampos.Visible)
            {
                lblErroCampos.Visible = false;
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (lblUsuarioSalvo.Visible)
            {
                lblUsuarioSalvo.Visible = false;
            }
            if (lblErroEmail.Visible)
            {
                lblErroEmail.Visible = false;
            }

            // Isso esconde o erro de "Campos Obrigatórios"
            if (lblErroCampos.Visible)
            {
                lblErroCampos.Visible = false;
            }
        }


        private void txtNome_TextChanged(object sender, EventArgs e)
        {

            if (lblUsuarioSalvo.Visible)
            {
                lblUsuarioSalvo.Visible = false;
            }

            if (lblErroCampos.Visible)
            {
                lblErroCampos.Visible = false;
            }
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

            if (lblUsuarioSalvo.Visible)
            {
                lblUsuarioSalvo.Visible = false;
            }

            if (lblErroCampos.Visible)
            {
                lblErroCampos.Visible = false;
            }
        }


        private void mskTelefone_TextChanged(object sender, EventArgs e)
        {
            // Esconde mensagens de sucesso
            if (lblUsuarioSalvo.Visible) lblUsuarioSalvo.Visible = false;

            // Esconde "Campos Obrigatórios"
            if (lblErroCampos.Visible) lblErroCampos.Visible = false;

            // --- NOVO: Esconde o erro específico de telefone ---
            if (lblErroTelefone.Visible) lblErroTelefone.Visible = false;
        }



        #endregion

        #region clicks errados

        private void lblAlertaUsuario_Click(object sender, EventArgs e)
        {

        }

        private void lblErro_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }



        private void label1_Click_1(object sender, EventArgs e)
        {

        }
        #endregion


        private void btnListaFuncionarios_Click(object sender, EventArgs e)
        {
            ListaFuncionários telaLista = new ListaFuncionários();

            // 2. Mostra a tela de lista. 
            // Usamos Show() para que a tela de Cadastro de Produto permaneça aberta.
            telaLista.Show();
        }
    }
}

