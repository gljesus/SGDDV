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
    public partial class PagamentoVenda : Form
    {

        // Propriedades para devolver o resultado para a tela de Venda
        public bool PagamentoConfirmado { get; private set; } = false;
        public List<Pagamento> ListaParcelas { get; private set; }

        private decimal _valorTotal;

        private bool _autorizacaoConcedida = false;
        public PagamentoVenda(decimal valorTotal)
        {
            InitializeComponent();

            // --- LIGAÇÃO DO EVENTO (Se não fez pelo Design) ---
            numParcelas.ValueChanged += numParcelas_ValueChanged;
            // --------------------------------------------------

            _valorTotal = valorTotal;
            ListaParcelas = new List<Pagamento>();

            // Configuração Inicial
            lblTotal.Text = _valorTotal.ToString("C2");

            // !!! ESTA LINHA É A MAIS IMPORTANTE !!!
            // Ela cria as colunas ANTES de você selecionar o cartão
            ConfigurarGrid();

            // Seleciona o primeiro item (ex: Dinheiro) para iniciar
            if (cboFormaPagamento.Items.Count > 0)
                cboFormaPagamento.SelectedIndex = 0;
        }

        private void ConfigurarGrid()
        {
            dgvParcelas.Columns.Clear();
            dgvParcelas.Columns.Add("Num", "Nº");
            dgvParcelas.Columns.Add("Valor", "Valor");
            dgvParcelas.Columns.Add("Vencimento", "Vencimento");

            dgvParcelas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParcelas.AllowUserToAddRows = false;
            dgvParcelas.ReadOnly = true;
            dgvParcelas.RowHeadersVisible = false;
        }

        private void cboFormaPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            string formaSelecionada = cboFormaPagamento.SelectedItem?.ToString();

            if (formaSelecionada == "Cartão de Crédito")
            {
                // --- MODO CRÉDITO: MOSTRA TUDO ---
                lblQtdParcelas.Visible = true;
                numParcelas.Visible = true;
                dgvParcelas.Visible = true;

                // Garante que o minimo seja 1 e recarrega
                if (numParcelas.Value < 1) numParcelas.Value = 1;

                GerarParcelas(); // Recalcula baseado no número da caixinha
            }
            else
            {
                // --- MODO DÉBITO OU DINHEIRO: ESCONDE TUDO ---
                lblQtdParcelas.Visible = false;
                numParcelas.Visible = false;
                dgvParcelas.Visible = false;

                // Gera internamente uma parcela única (À Vista)
                GerarParcelaUnica(formaSelecionada);
            }
        }

        private void numParcelas_ValueChanged(object sender, EventArgs e)
        {
            // Só recalcula se estivermos no modo Crédito
            if (cboFormaPagamento.SelectedItem?.ToString() == "Cartão de Crédito")
            {
                GerarParcelas();
            }
        }
        private void GerarParcelas()
        {
            // Limpa a tabela e a lista antes de recalcular
            dgvParcelas.Rows.Clear();
            ListaParcelas.Clear();

            // 1. REGRA: MÁXIMO DE 6 PARCELAS (COM AUTORIZAÇÃO DE GERENTE SE PASSAR)
            if (numParcelas.Value > 6)
            {
                // Verifica se já foi autorizado anteriormente. Se NÃO foi, pede agora.
                if (!_autorizacaoConcedida)
                {
                    // Instancia a tela de Autorização
                    using (AutorizacaoGerente telaAuth = new AutorizacaoGerente())
                    {
                        // Abre como Dialog (pausa o código aqui até fechar a janelinha)
                        telaAuth.ShowDialog();

                        if (telaAuth.Autorizado)
                        {
                            // O gerente colocou a senha correta
                            _autorizacaoConcedida = true;
                        }
                        else
                        {
                            // Cancelou ou errou a senha
                            MessageBox.Show("Parcelamento acima de 6 vezes requer autorização do gerente.",
                                            "Não Autorizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Retorna o valor para 6
                            numParcelas.Value = 6;

                            // O 'return' é essencial aqui para parar este cálculo e esperar o evento 
                            // 'ValueChanged' disparar novamente com o valor 6
                            return;
                        }
                    }
                }
                // Se chegar aqui, ou é <= 6 ou já tem '_autorizacaoConcedida == true'
            }

            int qtd = (int)numParcelas.Value;
            if (qtd <= 0) return;

            // Calcula o valor da parcela
            decimal valorParcela = Math.Round(_valorTotal / qtd, 2);
            decimal diferenca = _valorTotal - (valorParcela * qtd); // Ajuste de centavos

            // 2. REGRA: MÍNIMO DE R$ 50,00 POR PARCELA
            if (valorParcela < 50)
            {
                MessageBox.Show($"O valor da parcela (R$ {valorParcela:F2}) não pode ser inferior a R$ 50,00.",
                                "Regra de Negócio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numParcelas.Value = 1;
                return;
            }

            // --- GERAÇÃO DAS PARCELAS ---
            DateTime dataHoje = DateTime.Now;

            for (int i = 1; i <= qtd; i++)
            {
                // Soma a diferença de centavos na última parcela
                decimal valorAtual = (i == qtd) ? valorParcela + diferenca : valorParcela;

                // Vencimento: Dia X dos meses subsequentes
                DateTime vencimento = dataHoje.AddMonths(i);

                // Adiciona na Grid Visual
                dgvParcelas.Rows.Add(i, valorAtual.ToString("C2"), vencimento.ToString("dd/MM/yyyy"));

                // Adiciona na Lista para Salvar
                ListaParcelas.Add(new Pagamento()
                {
                    Valor = valorAtual,
                    DataVencimento = vencimento,
                    FormaPagamento = "Cartão de Crédito"
                });
            }
        }


        private void GerarParcelaUnica(string formaPagamento)
        {
            // Limpa a lista anterior
            ListaParcelas.Clear();

            // Cria um pagamento único
            var pagamento = new Pagamento()
            {
                Valor = _valorTotal,
                DataVencimento = DateTime.Now,
                FormaPagamento = formaPagamento
            };

            // --- CORREÇÃO: SE FOR DINHEIRO OU DÉBITO, JÁ ESTÁ PAGO! ---
            if (formaPagamento == "Dinheiro" || formaPagamento == "Cartão de Débito")
            {
                pagamento.DataPagamento = DateTime.Now; // Preenche a data de pagamento
            }

            ListaParcelas.Add(pagamento);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            // Validação simples
            if (ListaParcelas.Count == 0)
            {
                GerarParcelaUnica(cboFormaPagamento.SelectedItem.ToString());
            }

            PagamentoConfirmado = true;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            PagamentoConfirmado = false;
            this.Close();
        }
    }
    
}

