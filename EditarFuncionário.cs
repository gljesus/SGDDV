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
    public partial class EditarFuncionário : Form
    {

        private Usuario _usuarioAtual;

        // O construtor recebe o usuário que veio da outra tela
        public EditarFuncionário(Usuario usuario)
        {
            InitializeComponent();
            _usuarioAtual = usuario;

           
            lblAlerta.Visible = false;         // Sucesso
            lblAlertaEmail.Visible = false;    // Erro Email
            lblAlertaTelefone.Visible = false; // Erro Telefone

            txtNome.TextChanged += EsconderAlertas;
            txtEmail.TextChanged += EsconderAlertas;
            mskTelefone.TextChanged += EsconderAlertas;
            txtSenha.TextChanged += EsconderAlertas;
            cmbPerfil.SelectedIndexChanged += EsconderAlertas;

            CarregarDadosNaTela();

            // Foco inicial no nome
            txtNome.Select();
        }

        private void EsconderAlerta(object sender, EventArgs e)
        {
            if (lblAlerta.Visible) lblAlerta.Visible = false;
            if (lblAlertaEmail.Visible) lblAlertaEmail.Visible = false;
            if (lblAlertaTelefone.Visible) lblAlertaTelefone.Visible = false;
        }

        private void EsconderAlertas(object sender, EventArgs e)
        {
            if (lblAlerta.Visible) lblAlerta.Visible = false;
            if (lblAlertaEmail.Visible) lblAlertaEmail.Visible = false;
            if (lblAlertaTelefone.Visible) lblAlertaTelefone.Visible = false;
        }

        private void CarregarDadosNaTela()
        {
            // Preenche as caixas de texto com os dados atuais do banco
            txtNome.Text = _usuarioAtual.Nome;
            txtEmail.Text = _usuarioAtual.Email;
            mskTelefone.Text = _usuarioAtual.Telefone;

            // Limpa os itens do ComboBox antes de adicionar novos
            cmbPerfil.Items.Clear();
            cmbPerfil.Items.Add("Gerente");
            cmbPerfil.Items.Add("Vendedor");
            cmbPerfil.Items.Add("Operador de Caixa");

            // Preenche o ComboBox com o cargo atual
            if (_usuarioAtual.Credencial.Gerente)
                cmbPerfil.SelectedItem = "Gerente";  // Alterado para SelectedItem
            else if (_usuarioAtual.Credencial.Vendedor)
                cmbPerfil.SelectedItem = "Vendedor"; // Alterado para SelectedItem
            else if (_usuarioAtual.Credencial.OperadorCaixa)
                cmbPerfil.SelectedItem = "Operador de Caixa"; // Alterado para SelectedItem
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string novoEmail = txtEmail.Text.Trim();
            string novoTelefone = mskTelefone.Text.Trim();

            //  Verifica E-MAIL duplicado
            if (UsuarioRepository.EmailExiste(novoEmail, _usuarioAtual.Id))
            {
                lblAlertaEmail.Text = "E-mail já cadastrado!";
                lblAlertaEmail.Visible = true;

                txtEmail.Focus();    
                txtEmail.SelectAll(); // Seleciona o texto para facilitar edição
                return;               
            }

            //  Verifica TELEFONE duplicado
            if (UsuarioRepository.TelefoneExiste(novoTelefone, _usuarioAtual.Id))
            {
                lblAlertaTelefone.Text = "Telefone já cadastrado!";
                lblAlertaTelefone.Visible = true;

                mskTelefone.Focus();
                mskTelefone.SelectAll();
                return;             
            }

            

            _usuarioAtual.Nome = txtNome.Text;
            _usuarioAtual.Email = novoEmail;
            _usuarioAtual.Telefone = novoTelefone;

            // Reseta e define o perfil
            _usuarioAtual.Credencial.Gerente = false;
            _usuarioAtual.Credencial.Vendedor = false;
            _usuarioAtual.Credencial.OperadorCaixa = false;

            string perfil = cmbPerfil.Text;
            if (perfil == "Gerente") _usuarioAtual.Credencial.Gerente = true;
            else if (perfil == "Vendedor") _usuarioAtual.Credencial.Vendedor = true;
            else if (perfil.StartsWith("Op") || perfil == "Operador de Caixa") _usuarioAtual.Credencial.OperadorCaixa = true;

          
            if (!string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                _usuarioAtual.Credencial.Senha = txtSenha.Text;
            }

            try
            {
                UsuarioRepository.SaveOrUpdate(_usuarioAtual);

               
                lblAlerta.Text = "Dados atualizados com sucesso!";
                lblAlerta.Visible = true;

              
                txtSenha.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro crítico ao salvar: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
