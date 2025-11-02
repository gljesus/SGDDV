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
    public partial class RelatorioVenda : Form
    {
        public RelatorioVenda()
        {

            InitializeComponent();
            ConfigurarGrid();

            // Datas padrão: Início do mês até agora
            dtpInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFim.Value = DateTime.Now;
           
        }

        private void ConfigurarGrid()
        {
            dgvRelatorio.Columns.Clear();

            // Criação das colunas
            dgvRelatorio.Columns.Add("Vendedor", "Vendedor");
            dgvRelatorio.Columns.Add("TotalVendas", "Total Vendido (R$)");
            dgvRelatorio.Columns.Add("Comissao", "Comissão Gerada (R$)");

            // Formatação
            dgvRelatorio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRelatorio.AllowUserToAddRows = false;
            dgvRelatorio.ReadOnly = true;
            dgvRelatorio.RowHeadersVisible = false;


            dgvRelatorio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

           
            dgvRelatorio.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
            dgvRelatorio.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarRelatorio();
        }
        private void CarregarRelatorio()
        {
            try
            {
                // Ajusta datas para cobrir o dia inteiro
                DateTime dataInicio = dtpInicio.Value.Date;
                DateTime dataFim = dtpFim.Value.Date.AddDays(1).AddTicks(-1);

                using (var db = new Repository())
                {
                    //  Busca TODAS as vendas do período
                
                    var vendasNoPeriodo = db.Compras
                        .Include(c => c.Usuario)
                        .Include(c => c.Itens)
                        .Where(c => c.Efetivacao >= dataInicio && c.Efetivacao <= dataFim)
                        .ToList();

                    //  Agrupa por Usuário (ID)
                   
                    var agrupamento = vendasNoPeriodo
                        .GroupBy(v => v.Usuario != null ? v.Usuario.Id : 0)
                        .Select(grupo => new
                        {
                            // Pega o nome do Usuário (seja Gerente ou Vendedor)
                            NomeVendedor = grupo.First().Usuario != null ? grupo.First().Usuario.Nome : "Vendas sem Usuário",

                            TotalVendido = grupo.Sum(c => c.CalcularTotal()),

                            // Mantém o cálculo de comissão visual (1%)
                            TotalComissao = grupo.Sum(c => c.CalcularTotal() * 0.01m)
                        })
                        .ToList();

                    // Preenche a Tabela (Grid)
                    dgvRelatorio.Rows.Clear();
                    decimal totalGeralEmpresa = 0;

                    foreach (var item in agrupamento)
                    {
                        dgvRelatorio.Rows.Add(
                            item.NomeVendedor,
                            item.TotalVendido.ToString("C2"),
                            item.TotalComissao.ToString("C2")
                        );

                        totalGeralEmpresa += item.TotalVendido;
                    }

                    // Exibe o Totalzão lá embaixo
                    if (lblFim != null)
                        lblFim.Text = $"Valor Total (R$): {totalGeralEmpresa.ToString("C2")}";

                    if (agrupamento.Count == 0)
                    {
                        MessageBox.Show("Nenhuma venda encontrada neste período.", "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dgvRelatorio.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
