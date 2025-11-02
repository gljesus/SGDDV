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
    public partial class ListaInadimplentes : Form
    {
        public ListaInadimplentes()
        {
            InitializeComponent();
            ConfigurarListView();
            CarregarDados();
        }
        private void ConfigurarListView()
        {
            lvwDevedores.View = View.Details;
            lvwDevedores.FullRowSelect = true;
            lvwDevedores.GridLines = true;
            lvwDevedores.MultiSelect = false; // Força selecionar apenas um por vez

            
            lvwDevedores.Columns.Add("Cód", 60);
            lvwDevedores.Columns.Add("Nome", 450);
            lvwDevedores.Columns.Add("CPF", 150);
            lvwDevedores.Columns.Add("Telefone", 200);
        }

        private void CarregarDados(string termoBusca = "")
        {
            try
            {
                lvwDevedores.Items.Clear();

                //  Busca apenas clientes com pendências no banco
                var listaDevedores = ClienteRepository.FindClientesComPendencias();
                int contadorVisual = 1;

                foreach (var cli in listaDevedores)
                {
                    
                    if (!string.IsNullOrEmpty(termoBusca))
                    {
                        if (!cli.Nome.ToUpper().Contains(termoBusca.ToUpper()))
                        {
                            continue;
                        }
                    }

                   
                    ListViewItem item = new ListViewItem(contadorVisual.ToString("00"));
                    item.SubItems.Add(cli.Nome);
                    item.SubItems.Add(cli.Cpf);
                    item.SubItems.Add(cli.Telefone);

                    
                    item.Tag = cli;

                    lvwDevedores.Items.Add(item);
                    contadorVisual++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes com pendências: " + ex.Message);
            }
        }

        // Evento do TextBox de Pesquisa
        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregarDados(txtPesquisar.Text.Trim());
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (lvwDevedores.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um cliente para quitar a dívida.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            Cliente clienteSelecionado = (Cliente)lvwDevedores.SelectedItems[0].Tag;

          
            QuitarDivida formPagamento = new QuitarDivida(clienteSelecionado.Id);

           
            formPagamento.ShowDialog();

           
            CarregarDados(txtPesquisar.Text);
        }

        private void txtPesquisar_TextChanged_1(object sender, EventArgs e)
        {
            CarregarDados(txtPesquisar.Text.Trim());
        }
    }
}
