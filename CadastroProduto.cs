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
    public partial class CadastroProduto : Form
    {
        public CadastroProduto()
        {
            InitializeComponent();
        }

        #region clicks errados
        private void nudPreco_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        #endregion

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                // --- 1. VALIDAÇÃO DE CAMPOS VAZIOS ---
                // Se falhar, mostra lblCampos e foca no controle específico
                if (string.IsNullOrWhiteSpace(txtNome.Text))
                {
                    MostrarErroCampos(txtNome);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPreco.Text))
                {
                    MostrarErroCampos(txtPreco);
                    return;
                }

                // Supondo que txtQuantidade seja o campo de quantidade atual
                if (string.IsNullOrWhiteSpace(txtQuantidade.Text))
                {
                    MostrarErroCampos(txtQuantidade);
                    return;
                }

                if (cmbCategoria.SelectedIndex == -1)
                {
                    MostrarErroCampos(cmbCategoria);
                    return;
                }



                // --- 2. VERIFICAR SE O PRODUTO JÁ EXISTE ---
                using (Repository dbContext = new Repository())
                {
                    var produtoExistente = dbContext.Produtos
                        .FirstOrDefault(p => p.Nome.Equals(txtNome.Text, StringComparison.OrdinalIgnoreCase));

                    if (produtoExistente != null)
                    {
                        // Produto já existe, exibe alerta e dá foco no campo txtNome
                        lblAlertaProduto.Visible = true;
                        lblAlertaProduto.Text = "Produto já cadastrado!";

                        // Dá o foco no campo de nome
                        txtNome.Focus();
                        txtNome.SelectAll();  // Seleciona todo o texto no campo txtNome para que o usuário possa digitar ou corrigir

                        return;
                    }

                    // --- 2. CONVERSÕES ---

                    if (!decimal.TryParse(txtPreco.Text, out decimal preco) || preco <= 0)
                    {
                        MessageBox.Show("Preço inválido.");
                        txtPreco.Focus();
                        return;
                    }

                    // Parse da Quantidade
                    if (!uint.TryParse(txtQuantidade.Text, out uint quantidade))
                    {
                        MessageBox.Show("Quantidade inválida.");
                        txtQuantidade.Focus();
                        return;
                    }

                    // Parse do Estoque Mínimo (Se for um campo digitável txtEstoqueMinimo)
                    // Se o estoque mínimo for fixo no código (ex: 10), use o valor fixo.
                    // Vou assumir que você tem um txtEstoque ou usa o valor padrão da classe.

                    Produto temp = new Produto();
                    // Se o usuário digita o estoque minimo em algum lugar, pegue de lá. 
                    // Se for fixo da classe (ex: 10), usamos temp.EstoqueMinimo.

                    // --- 3. VALIDAÇÃO DE REGRA DE NEGÓCIO (ESTOQUE MÍNIMO) ---
                    // A lógica: Se a quantidade cadastrada for menor que o mínimo permitido
                    if (quantidade < temp.EstoqueMinimo)
                    {
                        // Mostra o label lblEstoqueMinimo e foca no campo de quantidade
                        if (lblEstoqueMinimo != null)
                        {
                            lblEstoqueMinimo.Text = $"Qtd menor que o mínimo ({temp.EstoqueMinimo}).";
                            lblEstoqueMinimo.Visible = true;
                            lblEstoqueMinimo.BringToFront();
                        }
                        else
                        {
                            MessageBox.Show($"A quantidade não pode ser menor que {temp.EstoqueMinimo}.");
                        }

                        if (lblCampos != null) lblCampos.Visible = false; // Garante que o outro erro suma
                        txtQuantidade.Focus(); // Manda o cursor para a pessoa corrigir
                        return;
                    }


                    // --- 4. SALVAR ---
                    Produto produto = new Produto();
                    produto.Nome = txtNome.Text;
                    produto.Preco = preco;
                    produto.Estoque = quantidade; // Salvando a quantidade
                    produto.Categoria = (Categoria)cmbCategoria.SelectedItem;
                    produto.Ativo = true;

                    ProdutoRepository.SaveOrUpdate(produto);

                    // --- SUCESSO ---
                    LimparCampos();

                    // Esconde erros
                    if (lblCampos != null) lblCampos.Visible = false;
                    if (lblEstoqueMinimo != null) lblEstoqueMinimo.Visible = false;

                    if (lblSalvo != null)
                    {
                        lblSalvo.Text = "Salvo com sucesso!";
                        lblSalvo.Visible = true;
                        lblSalvo.BringToFront();
                    }

                    txtNome.Focus();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro crítico ao salvar: " + ex.Message);
            }
        }

        private void LimparErro_TextChanged(object sender, EventArgs e)
        {
            // Se a label de campos obrigatórios estiver visível, esconde
            if (lblCampos != null && lblCampos.Visible)
            {
                lblCampos.Visible = false;
            }

            if (lblAlertaProduto != null && lblAlertaProduto.Visible)
            {
                lblAlertaProduto.Visible = false;
            }

            // Se a label de estoque mínimo estiver visível, esconde
            if (lblEstoqueMinimo != null && lblEstoqueMinimo.Visible)
            {
                lblEstoqueMinimo.Visible = false;
            }

            // Se tiver label de sucesso, esconde também
            if (lblSalvo != null) lblSalvo.Visible = false;

        }

        // 2. Evento para impedir letras, aceitando apenas números e Backspace
        private void ApenasNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verifica se a tecla NÃO é controle (como backspace) E NÃO é dígito (número)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // "Handled = true" significa: o evento foi tratado, ignore a tecla (não escreva)
            }
        }



        private void MostrarErroEstoqueMinimo(Control campoParaFocar, uint minimo)
        {
            if (lblEstoqueMinimo != null)
            {
                lblEstoqueMinimo.Text = $"Estoque menor que o mínimo ({minimo}).";
                lblEstoqueMinimo.Visible = true;
                lblEstoqueMinimo.BringToFront();
            }
            else
            {
                // Caso esqueça de criar o label, avisa por Message
                MessageBox.Show($"O estoque não pode ser menor que {minimo}.");
            }

            if (lblSalvo != null) lblSalvo.Visible = false;
            campoParaFocar.Focus();
        }


        private void MostrarErroCampos(Control campoParaFocar)
        {
            if (lblCampos != null)
            {
                lblCampos.Text = "Preencha todos os campos.";
                lblCampos.Visible = true;
                lblCampos.BringToFront();
            }
            else
            {
                MessageBox.Show("Preencha todos os campos.");
            }

            if (lblSalvo != null) lblSalvo.Visible = false;

            campoParaFocar.Focus();
        }



        private void LimparCampos()
        {
            txtNome.Text = "";
            txtPreco.Text = "";
            txtQuantidade.Text = "";
            cmbCategoria.SelectedIndex = -1;
        }

        private void CadastroProduto_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
        }

        private void CarregarCategorias()
        {
            try
            {
                // Usa a estrutura que JÁ EXISTE no seu CategoriaRepository
                List<Categoria> listaCategorias = CategoriaRepository.FindAll();

                cmbCategoria.DataSource = listaCategorias;
                cmbCategoria.DisplayMember = "Nome"; // O campo que aparece para o usuário
                cmbCategoria.ValueMember = "Id";     // O campo de valor (embora vamos usar o objeto inteiro)
                cmbCategoria.SelectedIndex = -1;     // Começa vazio
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message);
            }
        }

        private void btnNovaCategoria_Click(object sender, EventArgs e)
        {
            AdicionarCategoria frm = new AdicionarCategoria();

            // 1. Abre a janela e ESPERA o usuário fechar ela (ShowDialog)
            frm.ShowDialog();

            // 2. Assim que a linha de cima terminar (usuário fechou), o código desce pra cá.
            // Então, recarregamos a lista do banco de dados:
            CarregarCategorias();
        }


        #region key ups
        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter) txtPreco.Focus();
        }


        private void nudPreco_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void nudEstoque_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void cmbCategoria_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtQuantidade.Focus();
        }

        private void txtQuantidade_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void txtPreco_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtEstoque.Focus();
        }

        private void txtEstoque_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) cmbCategoria.Focus();

        }

        #endregion

        private void chbAtivo_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnListaProduto_Click(object sender, EventArgs e)
        {
            ListaProdutos telaLista = new ListaProdutos();

            // 2. Mostra a tela de lista. 
            // Usamos Show() para que a tela de Cadastro de Produto permaneça aberta.
            telaLista.Show();
        }
    }
}
