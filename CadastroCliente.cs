using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Trabalho
{
    public partial class CadastroCliente : Form
    {

        private Cliente _clienteEmEdicao;
        private static CadastroCliente? _instance;
        public CadastroCliente()
        {
            InitializeComponent();
            txtCpf.KeyPress += txtCpf_KeyPress;

        }

        public CadastroCliente(Cliente cliente) : this()
        {
            _clienteEmEdicao = cliente;

            // Preenche os campos da tela com os dados do cliente
            txtNome.Text = cliente.Nome;
            txtCpf.Text = cliente.Cpf;
            mskTelefone.Text = cliente.Telefone;

            // Muda o texto da janela
            this.Text = "Editar Cliente";
        }

        public static CadastroCliente GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new CadastroCliente();
            }
            return _instance;
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtCpf.Clear();
            mskTelefone.Clear();

            lblClienteSalvo.Visible = false;
            lblAlertaCpf.Visible = false;
            lblAlertaTelefone.Visible = false;
            lblErroCampos.Visible = false;

            txtNome.Focus();
        }




        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new Repository())
                {
                    Cliente cliente;

                    // VERIFICA SE É EDIÇÃO OU NOVO
                    if (_clienteEmEdicao != null)
                    {
                        // Edição: Busca o cliente existente no banco para atualizar
                        cliente = db.Clientes.Find(_clienteEmEdicao.Id);
                    }
                    else
                    {
                        // Novo: Cria um objeto zerado
                        cliente = new Cliente();
                        db.Clientes.Add(cliente); // Marca para adicionar
                    }

                    // Atualiza os dados
                    cliente.Nome = txtNome.Text;
                    cliente.Cpf = txtCpf.Text;
                    cliente.Telefone = mskTelefone.Text;

                    db.SaveChanges(); // Salva no banco

                    MessageBox.Show("Cliente salvo com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }


        #region keys ups
        private void txtCpf_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) mskTelefone.Focus();
        }

        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtCpf.Focus();
        }

        private void mskTelefone_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtNome.Focus();
        }

        #endregion

        #region txt changed
        private void txtCpf_TextChanged(object sender, EventArgs e)
        {
            if (lblAlertaCpf.Visible) lblAlertaCpf.Visible = false;
            if (lblErroCampos.Visible) lblErroCampos.Visible = false;
            if (lblClienteSalvo.Visible) lblClienteSalvo.Visible = false;
        }

        private void mskTelefone_TextChanged(object sender, EventArgs e)
        {
            if (lblAlertaTelefone.Visible) lblAlertaTelefone.Visible = false;
            if (lblErroCampos.Visible) lblErroCampos.Visible = false;
            if (lblClienteSalvo.Visible) lblClienteSalvo.Visible = false;
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            if (lblErroCampos.Visible) lblErroCampos.Visible = false;
            if (lblClienteSalvo.Visible) lblClienteSalvo.Visible = false;

        }
        #endregion

        private void CadastroCliente_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void txtCpf_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // "Handled = true" significa "o sistema já tratou, ignore essa tecla"
            }
        }
    }
}