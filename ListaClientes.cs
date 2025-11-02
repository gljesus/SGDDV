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
    public partial class ListaClientes : Form
    {
        public ListaClientes()
        {
            InitializeComponent();
            ConfigurarListView();
            CarregarDados();
        }

        private void ConfigurarListView()
        {
            lvwClientes.View = View.Details;
            lvwClientes.FullRowSelect = true;
            lvwClientes.GridLines = true;

         
            lvwClientes.Columns.Add("Cód", 60);    
            lvwClientes.Columns.Add("Nome", 450);    
            lvwClientes.Columns.Add("CPF", 150);     
            lvwClientes.Columns.Add("Telefone", 200);
        }

        //  MÉTODO PRINCIPAL DE BUSCA 
        private void CarregarDados(string termoBusca = "")
        {
            try
            {
                lvwClientes.Items.Clear();

                var lista = ClienteRepository.FindAll();
                int contadorVisual = 1;

                foreach (var cli in lista)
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

                    lvwClientes.Items.Add(item);
                    contadorVisual++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar: " + ex.Message);
            }
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregarDados(txtPesquisar.Text.Trim());
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lvwClientes.SelectedItems.Count == 0) return;

            Cliente clienteSelecionado = (Cliente)lvwClientes.SelectedItems[0].Tag;
            CadastroCliente form = new CadastroCliente(clienteSelecionado);

            if (form.ShowDialog() == DialogResult.OK)
            {
                // Recarrega mantendo o que estava escrito na pesquisa
                CarregarDados(txtPesquisar.Text);
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            CadastroCliente form = new CadastroCliente();
            if (form.ShowDialog() == DialogResult.OK)
            {
                // Limpa a pesquisa e recarrega tudo
                txtPesquisar.Text = "";
                CarregarDados();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            // 1. Verifica se selecionou alguém
            if (lvwClientes.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um cliente para remover.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Pega o cliente selecionado
            Cliente clienteSelecionado = (Cliente)lvwClientes.SelectedItems[0].Tag;

            // 3. Pergunta com ÍCONE DE ALERTA (Warning) e Botão Padrão sendo o NÃO (Button2)
            DialogResult resposta = MessageBox.Show(
                $"Tem certeza absoluta que deseja excluir o cliente:\n\n'{clienteSelecionado.Nome}'?\n\nEssa ação não pode ser desfeita.",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, // Ícone Amarelo Grande de Alerta
                MessageBoxDefaultButton.Button2 // O foco já vem no "Não" por segurança
            );

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    ClienteRepository.Remove(clienteSelecionado.Id);
                    CarregarDados(txtPesquisar.Text);

                    // Confirmação de Sucesso com ícone azul
                    MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
