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


    public partial class EditarProduto : Form
    {

        private Produto _produto;
        public EditarProduto(Produto produtoRecebido)
        {
            InitializeComponent();

            _produto = produtoRecebido;

            CarregarCategorias();
            PreencherCampos();

           
            txtNome.TextChanged += LimparMensagem;
            txtPreco.TextChanged += LimparMensagem;
            txtQuantidade.TextChanged += LimparMensagem;

           
            txtEstoqueMinimo.TextChanged += LimparMensagem;

           
            cmbCategoria.SelectionChangeCommitted += LimparMensagem;
            cmbAtivo.CheckedChanged += LimparMensagem;

        }

        private void LimparMensagem(object sender, EventArgs e)
        {
            if (lblMensagem != null && lblMensagem.Visible)
                lblMensagem.Visible = false;

            if (lblCampos != null && lblCampos.Visible)
                lblCampos.Visible = false;

            if (lblEstoqueMinimo != null && lblEstoqueMinimo.Visible)
                lblEstoqueMinimo.Visible = false;
        }

        private void CarregarCategorias()
        {
            using (var db = new Repository())
            {
                cmbCategoria.DataSource = db.Categorias.ToList();
                cmbCategoria.DisplayMember = "Nome";
                cmbCategoria.ValueMember = "Id";
            }
        }

        private void PreencherCampos()
        {
            if (_produto == null) return;

            txtNome.Text = _produto.Nome;
            txtPreco.Text = _produto.Preco.ToString("N2");
            txtQuantidade.Text = _produto.Estoque.ToString();

            txtEstoqueMinimo.Text = _produto.EstoqueMinimo.ToString();

            if (_produto.CategoriaId > 0)
            {
                cmbCategoria.SelectedValue = _produto.CategoriaId;
            }

            cmbAtivo.Checked = _produto.Ativo;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (lblCampos != null) lblCampos.Visible = false;
            if (lblEstoqueMinimo != null) lblEstoqueMinimo.Visible = false;
            if (lblMensagem != null) lblMensagem.Visible = false;

            //  VALIDAÇÃO CAMPOS VAZIOS
            // Verifica Nome
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                lblCampos.Visible = true;
                txtNome.Focus();
                return;
            }

            // Verifica Preço
            if (string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                lblCampos.Visible = true;
                txtPreco.Focus();
                return;
            }

            // Verifica Quantidade
            if (string.IsNullOrWhiteSpace(txtQuantidade.Text))
            {
                lblCampos.Visible = true;
                txtQuantidade.Focus();
                return;
            }

            // Verifica Estoque Mínimo
            if (string.IsNullOrWhiteSpace(txtEstoqueMinimo.Text))
            {
                lblCampos.Visible = true;
                txtEstoqueMinimo.Focus();
                return;
            }

          
            if (uint.TryParse(txtQuantidade.Text, out uint estoqueAtual) &&
                uint.TryParse(txtEstoqueMinimo.Text, out uint estoqueMinimo))
            {
                if (estoqueAtual < estoqueMinimo)
                {
                   
                    lblEstoqueMinimo.Visible = true;
                    txtQuantidade.Focus(); 
                    return; 
                }
            }

            
            try
            {
                _produto.Nome = txtNome.Text;

                if (decimal.TryParse(txtPreco.Text, out decimal preco))
                    _produto.Preco = preco;

                if (uint.TryParse(txtQuantidade.Text, out uint estoque))
                    _produto.Estoque = estoque;

                if (uint.TryParse(txtEstoqueMinimo.Text, out uint estMinimo))
                    _produto.EstoqueMinimo = estMinimo;

                _produto.Ativo = cmbAtivo.Checked;

                if (cmbCategoria.SelectedValue != null)
                {
                    _produto.CategoriaId = (ulong)cmbCategoria.SelectedValue;
                    _produto.Categoria = null;
                }

                ProdutoRepository.SaveOrUpdate(_produto);

             
                lblMensagem.Text = "Salvo com sucesso!";
                lblMensagem.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
