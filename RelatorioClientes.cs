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
    public partial class RelatorioClientes : Form
    {
        public RelatorioClientes()
        {
            InitializeComponent();
            ConfigurarGrid();
            CarregarClientes();
        }
        private void ConfigurarGrid()
        {
            dgvCompras.Columns.Clear();
            dgvCompras.Columns.Add("Id", "Nº Compra");
            dgvCompras.Columns.Add("Data", "Data");
            dgvCompras.Columns.Add("Total", "Valor Total");
            dgvCompras.Columns.Add("Status", "Estado");

            dgvCompras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompras.AllowUserToAddRows = false;
            dgvCompras.ReadOnly = true;

            // ativa a seleção da linha inteira (menos o cabeçalho)
            dgvCompras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvCompras.RowHeadersVisible = false;
        }

        private void CarregarClientes()
        {
            try
            {
                // Carrega a lista para o ComboBox
                var lista = ClienteRepository.FindAll();

                
                lista.Insert(0, new Cliente { Id = 0, Nome = "Selecione um cliente..." });

                cboCliente.DataSource = lista;
                cboCliente.DisplayMember = "Nome";
                cboCliente.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes: " + ex.Message);
            }
        }


        private void cboClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCliente.SelectedValue == null) return;

            // Tenta converter o valor selecionado para ID (ulong)
            if (cboCliente.SelectedValue is ulong idCliente && idCliente > 0)
            {
                AnalisarCliente(idCliente);
            }
            else if (cboCliente.SelectedValue is Cliente c && c.Id > 0)
            {
               
                AnalisarCliente(c.Id);
            }
            else
            {
                // Limpa a tela se selecionar o "Selecione..."
                dgvCompras.Rows.Clear();
                lblStatus.Text = "---";
                lblStatus.ForeColor = Color.Black;
                lblTotalPeriodo.Text = "";
            }
        }
        private void AnalisarCliente(ulong idCliente)
        {
            try
            {
                using (var db = new Repository())
                {
                    var clienteCompleto = db.Clientes
                        .Include(c => c.Compras).ThenInclude(compra => compra.Pagamentos)
                        .Include(c => c.Compras).ThenInclude(compra => compra.Itens)
                        .FirstOrDefault(c => c.Id == idCliente);

                    if (clienteCompleto == null) return;

                    
                    //  VERIFICAÇÃO DE INADIMPLÊNCIA
                    
                    bool estaInadimplente = false;
                    decimal totalDivida = 0;

                    foreach (var compra in clienteCompleto.Compras)
                    {
                        //  Se a compra foi cancelada, não conta como dívida
                        if (compra.Estado == Estado.CANCELADA) continue;

                        foreach (var pag in compra.Pagamentos)
                        {
                            if (pag.DataVencimento.Date < DateTime.Now.Date && pag.DataPagamento == null)
                            {
                                estaInadimplente = true;
                                totalDivida += pag.Valor;
                            }
                        }
                    }

                    if (estaInadimplente)
                    {
                        lblStatus.Text = $"INADIMPLENTE (Dívida: {totalDivida:C2})";
                        lblStatus.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblStatus.Text = "SITUAÇÃO REGULAR";
                        lblStatus.ForeColor = Color.Green;
                    }

                    //  PREENCHE GRID (COM VISUAL CANCELADO)
                    // 
                    dgvCompras.Rows.Clear();

                    var historicoCompras = clienteCompleto.Compras
                        .OrderByDescending(c => c.Efetivacao)
                        .ToList();

                    decimal somaUltimos30Dias = 0;
                    DateTime dataCorte = DateTime.Now.Date.AddDays(-30);

                    foreach (var compra in historicoCompras)
                    {
                        decimal totalCompra = compra.CalcularTotal();

                        // Só soma no total do período se NÃO for cancelada
                        if (compra.Efetivacao >= dataCorte && compra.Estado != Estado.CANCELADA)
                        {
                            somaUltimos30Dias += totalCompra;
                        }

                        // Adiciona na tabela
                        int rowIndex = dgvCompras.Rows.Add(
                            compra.Id,
                            compra.Efetivacao.ToString("dd/MM/yyyy HH:mm"),
                            totalCompra.ToString("C2"),
                            compra.Estado.ToString()
                        );

                        // VISUAL: Se estiver cancelada, pinta de cinza e risca o texto
                        if (compra.Estado == Estado.CANCELADA)
                        {
                            dgvCompras.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                            dgvCompras.Rows[rowIndex].DefaultCellStyle.SelectionForeColor = Color.Gray; // Mantém cinza ao selecionar
                            dgvCompras.Rows[rowIndex].DefaultCellStyle.Font = new Font(dgvCompras.Font, FontStyle.Strikeout);
                        }
                    }

                    lblTotalPeriodo.Text = $"Total Gasto (Últimos 30 dias): {somaUltimos30Dias:C2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao analisar cliente: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvCompras.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma venda na lista para cancelar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Pega o ID e verifica o status atual
            ulong idVenda = Convert.ToUInt64(dgvCompras.SelectedRows[0].Cells["Id"].Value);
            string estadoAtual = dgvCompras.SelectedRows[0].Cells["Status"].Value.ToString();

            if (estadoAtual == "CANCELADA")
            {
                MessageBox.Show("Esta venda já está cancelada!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3. Pergunta de confirmação
            if (MessageBox.Show($"Tem certeza que deseja cancelar a Venda Nº {idVenda}?\n\nOs produtos serão devolvidos ao estoque.",
                "Confirmar Cancelamento", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                RealizarCancelamento(idVenda);
            }

        }
        private void RealizarCancelamento(ulong idVenda)
        {
            try
            {
                using (var db = new Repository())
                {
                    // Busca a venda, os itens e os produtos (para devolver estoque)
                    var vendaDb = db.Compras
                        .Include(c => c.Itens)
                        .ThenInclude(i => i.Produto)
                        .FirstOrDefault(c => c.Id == idVenda);

                    if (vendaDb != null)
                    {
                        // 1. Devolve os itens ao estoque
                        foreach (var item in vendaDb.Itens)
                        {
                            if (item.Produto != null)
                            {
                                item.Produto.Estoque += item.Quantidade;
                            }
                        }

                        // 2. Atualiza status para CANCELADA
                        vendaDb.Estado = Estado.CANCELADA;

                        // 3. Salva alterações (Estoque + Status)
                        db.SaveChanges();

                        MessageBox.Show("Venda cancelada com sucesso! Estoque atualizado.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 4. Recarrega a tela para mostrar a linha cinza e o novo status
                        if (cboCliente.SelectedValue != null)
                        {
                            // Recarrega usando o ID do cliente selecionado
                            if (cboCliente.SelectedValue is ulong id) AnalisarCliente(id);
                            else if (cboCliente.SelectedValue is Cliente c) AnalisarCliente(c.Id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cancelar venda: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
