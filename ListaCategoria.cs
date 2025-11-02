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
    public partial class ListaCategoria : Form
    {
        public ListaCategoria()
        {
            InitializeComponent();
            ConfigurarListView();
            CarregarDados();
        }
        private void ConfigurarListView()
        {
            lvwCategorias.View = View.Details;
            lvwCategorias.FullRowSelect = true;
            lvwCategorias.GridLines = true;

            // Colunas
            lvwCategorias.Columns.Add("ID", 50);
            lvwCategorias.Columns.Add("Nome", 300);
        }

        private void CarregarDados(string termoBusca = "")
        {
            try
            {
                lvwCategorias.Items.Clear();
                var lista = CategoriaRepository.FindAll();

                int contador = 1;

                foreach (var cat in lista)
                {
                    
                    if (!string.IsNullOrEmpty(termoBusca))
                    {
                       
                        if (!cat.Nome.ToUpper().Contains(termoBusca.ToUpper()))
                        {
                            continue;
                        }
                    }
                  

                    ListViewItem item = new ListViewItem(contador.ToString("00"));
                    item.SubItems.Add(cat.Nome);

                    item.Tag = cat; // Guarda o objeto real

                    lvwCategorias.Items.Add(item);
                    contador++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message);
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            AdicionarCategoria form = new AdicionarCategoria();
            if (form.ShowDialog() == DialogResult.OK)
            {
                CarregarDados(); // Atualiza a lista após fechar
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lvwCategorias.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione uma categoria para editar.");
                return;
            }

            // Pega a categoria selecionada da Tag
            Categoria categoriaSelecionada = (Categoria)lvwCategorias.SelectedItems[0].Tag;

            // Abre a janela passando a categoria 
            AdicionarCategoria form = new AdicionarCategoria(categoriaSelecionada);

            if (form.ShowDialog() == DialogResult.OK)
            {
                CarregarDados();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            // Verifica se tem seleção
            if (lvwCategorias.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione uma categoria para remover.");
                return;
            }

            Categoria categoriaSelecionada = (Categoria)lvwCategorias.SelectedItems[0].Tag;

            // Pergunta confirmando com o nome certo
            if (MessageBox.Show($"Tem certeza que deseja excluir '{categoriaSelecionada.Nome}'?",
                                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                   
                    CategoriaRepository.Delete(categoriaSelecionada.Id);

                     
                    CarregarDados();

                    MessageBox.Show("Excluído com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir: " + ex.Message);
                }
            }
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregarDados(txtPesquisar.Text.Trim());
        }
    }
}


