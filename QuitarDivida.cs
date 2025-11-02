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
    public partial class QuitarDivida : Form
    {

        private bool _carregando = false;
        public QuitarDivida()
        {
            InitializeComponent();
            ConfigurarGrid();
            CarregarClientes();

           
            dtpDataPagamento.Value = DateTime.Now;
            txtMultaTotal.Text = "R$ 0,00";
            txtValorFinal.Text = "R$ 0,00";
        }

        public QuitarDivida(ulong clienteId) : this() 
        {
           
            cboCliente.SelectedValue = clienteId;
        }

        private void ConfigurarGrid()
        {
            dgvParcelas.Columns.Clear();

            // 0. Coluna de Checkbox para selecionar
            DataGridViewCheckBoxColumn colCheck = new DataGridViewCheckBoxColumn();
            colCheck.Name = "Selecionar";
            colCheck.HeaderText = "Pagar";
            colCheck.Width = 50;
            dgvParcelas.Columns.Add(colCheck);

            // Outras colunas
            dgvParcelas.Columns.Add("Id", "ID"); // Oculto
            dgvParcelas.Columns.Add("Num", "Nº");
            dgvParcelas.Columns.Add("Vencimento", "Vencimento");
            dgvParcelas.Columns.Add("ValorOriginal", "Valor (R$)");
            dgvParcelas.Columns.Add("DiasAtraso", "Atraso (Dias)");
            dgvParcelas.Columns.Add("MultaCalc", "Multa (R$)");
            dgvParcelas.Columns.Add("TotalItem", "Total (R$)");

            // Formatação
            dgvParcelas.Columns["Id"].Visible = false; // Esconde o ID
            dgvParcelas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParcelas.AllowUserToAddRows = false;
            dgvParcelas.RowHeadersVisible = false;

            // Evento para detectar clique no Checkbox imediatamente
            dgvParcelas.CurrentCellDirtyStateChanged += dgvParcelas_CurrentCellDirtyStateChanged;
            dgvParcelas.CellValueChanged += dgvParcelas_CellValueChanged;
        }

        private void CarregarClientes()
        {
            try
            {
                var lista = ClienteRepository.FindAll();
                lista.Insert(0, new Cliente { Id = 0, Nome = "Selecione um cliente..." });

                cboCliente.DisplayMember = "Nome";
                cboCliente.ValueMember = "Id";
                cboCliente.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes: " + ex.Message);
            }
        }

        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCliente.SelectedValue is ulong idCliente && idCliente > 0)
            {
                CarregarComprasDoCliente(idCliente);
            }
            else
            {
                cboCompras.DataSource = null;
                dgvParcelas.Rows.Clear();
            }
        }
        private void CarregarComprasDoCliente(ulong idCliente)
        {
            try
            {
                using (var db = new Repository())
                {
                    // Busca compras que NÃO estão concluídas (Pendente ou Cancelada, mas foca em Pendente)
                    var compras = db.Compras
                        .Where(c => c.Cliente.Id == idCliente && c.Estado == Estado.PENDENTE)
                        .Select(c => new
                        {
                            Id = c.Id,
                            Descricao = $"Venda Nº {c.Id} - {c.Efetivacao:dd/MM/yyyy} - Total: {c.Pagamentos.Sum(p => p.Valor):C2}"
                        })
                        .ToList();

                    cboCompras.DisplayMember = "Descricao";
                    cboCompras.ValueMember = "Id";
                    cboCompras.DataSource = compras;

                    if (compras.Count == 0)
                    {
                        dgvParcelas.Rows.Clear();
                        MessageBox.Show("Este cliente não possui compras pendentes.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar compras: " + ex.Message);
            }
        }

        private void cboCompras_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCompras.SelectedValue is ulong idCompra)
            {
                CarregarParcelasDaCompra(idCompra);
            }
        }

        private void CarregarParcelasDaCompra(ulong idCompra)
        {
            _carregando = true;
            dgvParcelas.Rows.Clear();

            try
            {
                using (var db = new Repository())
                {
                    // Busca a compra e seus pagamentos
                    var compra = db.Compras
                        .Include(c => c.Pagamentos)
                        .FirstOrDefault(c => c.Id == idCompra);

                    if (compra != null)
                    {
                        int contador = 1;
                        foreach (var p in compra.Pagamentos.OrderBy(x => x.DataVencimento))
                        {
                            // Só mostra parcelas que AINDA NÃO FORAM PAGAS
                            if (p.DataPagamento == null)
                            {
                                // --- CÁLCULO DA MULTA (Visual) ---
                                decimal valorOriginal = p.Valor;
                                decimal multa = 0;
                                int diasAtraso = 0;

                                // Verifica se está vencida
                                if (p.DataVencimento.Date < DateTime.Now.Date)
                                {
                                    TimeSpan diff = DateTime.Now.Date - p.DataVencimento.Date;
                                    diasAtraso = diff.Days;

                                    // --- VOLTAMOS PARA 2% (0.02) ---
                                    double taxa = 0.02;

                                    // Math.Ceiling arredonda qualquer fração para o próximo mês inteiro
                                    // Ex: 1 dia de atraso conta como 1 mês de juros cheios
                                    double mesesAtraso = Math.Ceiling((double)diasAtraso / 30.0);

                                    // Juros Compostos: M = P * (1 + i)^n
                                    // Ex: 1000 * (1.02)^1 = 1020
                                    decimal montante = valorOriginal * (decimal)Math.Pow(1 + taxa, mesesAtraso);
                                    multa = montante - valorOriginal;
                                }

                                decimal total = valorOriginal + multa;

                                dgvParcelas.Rows.Add(
                                    false, // Checkbox
                                    p.Id,
                                    contador++,
                                    p.DataVencimento.ToString("dd/MM/yyyy"),
                                    valorOriginal.ToString("N2"),
                                    diasAtraso > 0 ? diasAtraso.ToString() : "-",
                                    multa.ToString("N2"),
                                    total.ToString("N2")
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar parcelas: " + ex.Message);
            }
            finally
            {
                _carregando = false;
                RecalcularTotaisTela();
            }
        }

        private void dgvParcelas_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvParcelas.IsCurrentCellDirty)
            {
                dgvParcelas.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvParcelas_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!_carregando && e.RowIndex >= 0 && e.ColumnIndex == 0) // Coluna 0 é o Checkbox
            {
                RecalcularTotaisTela();
            }
        }
        private void RecalcularTotaisTela()
        {
            decimal somaMulta = 0;
            decimal somaTotal = 0;

            foreach (DataGridViewRow row in dgvParcelas.Rows)
            {
                // Verifica se a checkbox está marcada
                bool isChecked = Convert.ToBoolean(row.Cells["Selecionar"].Value);

                if (isChecked)
                {
                    // Pega os valores das colunas (convertendo de string)
                    decimal multaItem = Convert.ToDecimal(row.Cells["MultaCalc"].Value);
                    decimal totalItem = Convert.ToDecimal(row.Cells["TotalItem"].Value);

                    somaMulta += multaItem;
                    somaTotal += totalItem;
                }
            }

            txtMultaTotal.Text = somaMulta.ToString("C2");
            txtValorFinal.Text = somaTotal.ToString("C2");
        }

        private void btnSelecionarTodas_Click(object sender, EventArgs e)
        {
            _carregando = true; // Pausa cálculo visual para não travar
            foreach (DataGridViewRow row in dgvParcelas.Rows)
            {
                row.Cells["Selecionar"].Value = true;
            }
            _carregando = false;
            RecalcularTotaisTela();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            List<ulong> idsParaPagar = new List<ulong>();

            foreach (DataGridViewRow row in dgvParcelas.Rows)
            {
                bool isChecked = Convert.ToBoolean(row.Cells["Selecionar"].Value);
                if (isChecked)
                {
                    idsParaPagar.Add(Convert.ToUInt64(row.Cells["Id"].Value));
                }
            }

            if (idsParaPagar.Count == 0)
            {
                MessageBox.Show("Selecione pelo menos uma parcela para quitar.");
                return;
            }

            if (MessageBox.Show($"Confirma o pagamento de {idsParaPagar.Count} parcela(s)?\nValor Total: {txtValorFinal.Text}",
                "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                using (var db = new Repository())
                {
                    if (cboCompras.SelectedValue == null) return;
                    ulong idCompraAtual = (ulong)cboCompras.SelectedValue;

                    // 2. Buscar a COMPRA inteira
                    var compraDb = db.Compras
                        .Include(c => c.Pagamentos)
                        .FirstOrDefault(c => c.Id == idCompraAtual);

                    if (compraDb == null) return;

                    // 3. Atualizar as parcelas selecionadas
                    foreach (var pag in compraDb.Pagamentos)
                    {
                        if (idsParaPagar.Contains(pag.Id))
                        {
                            pag.DataPagamento = dtpDataPagamento.Value;

                            // --- ATUALIZA VALOR NO BANCO COM A TAXA DE 2% ---
                            if (pag.DataVencimento.Date < DateTime.Now.Date)
                            {
                                TimeSpan diff = DateTime.Now.Date - pag.DataVencimento.Date;
                                int diasAtraso = diff.Days;

                                // --- VOLTAMOS PARA 2% (0.02) ---
                                double taxa = 0.02;

                                // Math.Ceiling para cobrar mês cheio
                                double mesesAtraso = Math.Ceiling((double)diasAtraso / 30.0);

                                // Recalcula o montante final para salvar
                                decimal novoValorComMulta = pag.Valor * (decimal)Math.Pow(1 + taxa, mesesAtraso);
                                pag.Valor = novoValorComMulta;
                            }
                        }
                    }

                    // 4. VERIFICAÇÃO FINAL
                    bool tudoPago = compraDb.Pagamentos.All(p => p.DataPagamento != null);

                    if (tudoPago)
                    {
                        compraDb.Estado = Estado.CONCLUIDA;
                    }

                    // 5. Salvar no Banco (UMA ÚNICA VEZ)
                    db.SaveChanges();

                    MessageBox.Show("Pagamento realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 6. Atualizar a tela
                    if (tudoPago)
                    {
                        if (cboCliente.SelectedValue != null)
                            CarregarComprasDoCliente((ulong)cboCliente.SelectedValue);
                    }
                    else
                    {
                        CarregarParcelasDaCompra(idCompraAtual);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao processar pagamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
