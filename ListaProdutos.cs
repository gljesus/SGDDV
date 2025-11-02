using Microsoft.EntityFrameworkCore;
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
    public partial class ListaProdutos : Form
    {
        public ListaProdutos()
        {
            InitializeComponent();

            chkEstoqueBaixo.CheckedChanged += (s, e) => CarregarProdutos();

            // Chama o carregamento assim que a tela abre
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            // Limpa tudo para recriar do zero
            lvwProdutos.Items.Clear();
            lvwProdutos.Columns.Clear();

            string termoPesquisa = txtPesquisar.Text;

            // Verifica se o checkbox do designer está marcado
            bool filtrarEstoqueBaixo = chkEstoqueBaixo.Checked;

            //  Configurações visuais
            lvwProdutos.View = View.Details;
            lvwProdutos.FullRowSelect = true;
            lvwProdutos.GridLines = true;

          
            lvwProdutos.Columns.Add("Código", 75);
            
            lvwProdutos.Columns.Add("Nome", 250);
            
            lvwProdutos.Columns.Add("Categoria", 150);
           
            lvwProdutos.Columns.Add("Preço", 100);
          
            lvwProdutos.Columns.Add("Estoque", 80);
           
            lvwProdutos.Columns.Add("Est. Mínimo", 90);
            
            lvwProdutos.Columns.Add("Estado", 80);

            using (var db = new Repository())
            {
                var query = db.Produtos
                    .Include(p => p.Categoria)
                    .AsQueryable();

                // Filtro de Nome
                if (!string.IsNullOrWhiteSpace(termoPesquisa))
                {
                    string termoFormatado = termoPesquisa.ToLower().Trim();
                    query = query.Where(p => p.Nome.ToLower().Contains(termoFormatado));
                }

                // Filtro de Estoque Baixo
                if (filtrarEstoqueBaixo)
                {
                    query = query.Where(p => p.Estoque <= p.EstoqueMinimo);
                }

                var produtos = query.ToList();

                foreach (var p in produtos)
                {
                    // Cria a linha (SubItem[0])
                    var item = new ListViewItem(p.Id.ToString());

                    // Adiciona as colunas 
                    item.SubItems.Add(p.Nome);                                      
                    item.SubItems.Add(p.Categoria?.Nome ?? "Sem Categoria");       
                    item.SubItems.Add(p.Preco.ToString("C2"));                     
                    item.SubItems.Add(p.Estoque.ToString());                        
                    item.SubItems.Add(p.EstoqueMinimo.ToString());                  
                    item.SubItems.Add(p.Ativo ? "Ativo" : "Inativo");              

                    
                    if (p.Estoque <= p.EstoqueMinimo)
                    {
                       
                        item.UseItemStyleForSubItems = false;

                        
                        item.SubItems[4].ForeColor = Color.Red;
                        item.SubItems[4].Font = new Font(lvwProdutos.Font, FontStyle.Bold); 
                    }

                    item.Tag = p;
                    lvwProdutos.Items.Add(item);
                }
            }
        }



        // Método auxiliar que abre a tela de edição
        private void AbrirEdicao()
        {
            if (lvwProdutos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Por favor, selecione um produto para editar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Recupera o item/objeto Produto selecionado (assumindo que ele está na Tag)
            ListViewItem itemSelecionado = lvwProdutos.SelectedItems[0];
            Produto produtoParaEditar = (Produto)itemSelecionado.Tag;

            // Abre a tela de edição
            EditarProduto tela = new EditarProduto(produtoParaEditar);

            tela.ShowDialog(); // <--- Aguarda a tela de edição fechar.

            // Recarrega a lista para mostrar as alterações
            CarregarProdutos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            AbrirEdicao();
        }

        private void lvwProdutos_DoubleClick(object sender, EventArgs e)
        {
            AbrirEdicao();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (lvwProdutos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Por favor, selecione um produto na lista para excluir.",
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Recupera o item selecionado
            ListViewItem itemSelecionado = lvwProdutos.SelectedItems[0];

            // Recupera o objeto Produto que guardamos na Tag (fazendo o cast)
            Produto produtoParaExcluir = (Produto)itemSelecionado.Tag;

            // Exibe uma caixa de diálogo para confirmação da exclusão
            DialogResult resultado = MessageBox.Show(
                $"Você tem certeza que deseja excluir o produto {produtoParaExcluir.Nome}?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                using (var db = new Repository())
                {
                    // Procura o produto no banco de dados usando o ID
                    var produto = db.Produtos.Find(produtoParaExcluir.Id);

                    if (produto != null)
                    {
                        // Exclui o produto do banco de dados
                        db.Produtos.Remove(produto);
                        db.SaveChanges();  // Salva as alterações no banco de dados
                    }
                    else
                    {
                        MessageBox.Show("Produto não encontrado no banco de dados.",
                                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                CarregarProdutos();
            }
        }

        private void btnNovoProduto_Click(object sender, EventArgs e)
        {
            // 1. Cria a instância da tela de cadastro
            CadastroProduto telaCadastro = new CadastroProduto();

            // 2. Abre a tela como um DIÁLOGO (modal).
            // O código da ListaProdutos PAUSA aqui.
            telaCadastro.ShowDialog();

            // 3. APÓS o fechamento, esta linha é executada.
            CarregarProdutos(); // Seu método de recarregamento da lista
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregarProdutos();
        }
    }
}
