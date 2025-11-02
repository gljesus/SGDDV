using MySqlX.XDevAPI;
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
    public partial class BuscarCliente : Form
    {
        private static BuscarCliente? _instance;

        // --- COLE AQUI AS NOVAS VARIÁVEIS ---
        private bool _autorizacaoTemporaria = false;
        private ulong _idClienteAutorizado = 0;
        // -------------------------------------

        #region DataSource

        private BindingList<Cliente>? Clientes;

        public void UpdateListClientes()
        {
            List<Cliente> lista;

            if (txtPesquisar.Text.Trim() == "")
            {
                lista = ClienteRepository.FindAll() ?? new List<Cliente>();
            }
            else
            {
                lista = ClienteRepository
                    .FindByParcialName(txtPesquisar.Text.Trim()) ?? new List<Cliente>();
            }

            // Se não tem nada na lista
            if (Clientes == null)
                Clientes = new BindingList<Cliente>();

            // Limpa a lista existente
            Clientes.Clear();

            // Adiciona os itens atualizados
            foreach (Cliente c in lista) Clientes.Add(c);

            // --- CORREÇÃO AQUI ---
            // Se houver clientes na lista, mostre o ListBox. Caso contrário, esconda.
            if (Clientes.Count > 0)
            {
                lstPesquisar.Visible = true;
            }
            else
            {
                lstPesquisar.Visible = false;
            }
        }

        #endregion
        public BuscarCliente()
        {
            InitializeComponent();

            VerificarPermissao();

            UpdateListClientes();

            lstPesquisar.DataSource = Clientes;
            lstPesquisar.DisplayMember = "Nome";

            this.ActiveControl = txtPesquisar;

            txtPesquisar.Enter += txtPesquisar_Enter!;
            txtPesquisar.Leave += txtPesquisar_Leave!;

            lstPesquisar.Enter += lstPesquisar_Enter!;
            lstPesquisar.Leave += lstPesquisar_Leave!;
            lstPesquisar.SelectedIndexChanged += lstPesquisar_SelectedIndexChanged!;
        }




        private void VerificarPermissao()
        {
            // PASSO 1: OBTÉM A CREDENCIAL USANDO A PROPRIEDADE ESTÁTICA
            Credencial credencialUsuarioLogado = Sistema.CredencialDoUsuarioLogado;

            // 2. VERIFICAÇÃO E DESABILITAÇÃO
            // Se a credencial não for nula E o perfil for OperadorCaixa:
            if (credencialUsuarioLogado != null && credencialUsuarioLogado.OperadorCaixa)
            {
                // O nome do seu botão de Cadastro de Cliente (assumido como btnCadastrar)
                btnCadastrar.Enabled = false;

                // Opcional: Mudar a cor de fundo para reforçar que está desabilitado
                // btnCadastrar.BackColor = SystemColors.Control; 
            }
        }

        // ... (o restante da sua classe BuscarCliente)


        public static BuscarCliente GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new BuscarCliente();
            }
            return _instance;
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            UpdateListClientes();
            pnlDados.Visible = false;
        }

        private void btnCompra_Click(object sender, EventArgs e)
        {
            if (lstPesquisar.SelectedItem == null)
            {
                MessageBox.Show("Selecione um cliente antes de continuar!");
                return;
            }
            // -------------------------------------

            lstPesquisar.Visible = false;

            // O restante do seu código continua igual...
            Venda v = Venda.GetInstance((Cliente)lstPesquisar.SelectedItem!);
            v.MdiParent = MdiParent;
            v.BringToFront();

            v.Show();

            lstPesquisar.ClearSelected();
            txtPesquisar.Clear();
            Hide();
        }

        private void txtPesquisar_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Confirmar();
            }
        }

        private void lstPesquisar_Click(object sender, EventArgs e)
        {
            Confirmar();
        }


        private void Confirmar()
        {
            if (lstPesquisar.SelectedItem == null) return;

            // Pega o objeto da lista apenas para ter o ID
            Cliente clienteDaLista = (Cliente)lstPesquisar.SelectedItem!;

            // 1. Busca os dados mais recentes no BANCO DE DADOS
            var clienteCompleto = ClienteRepository.FindByIdWithHistorico(clienteDaLista.Id);

            if (clienteCompleto == null) return;

            // Preenche dados visuais
            lblNome.Text = clienteCompleto.Nome;
            lblCpf.Text = clienteCompleto.Cpf;
            lblEmailText.Text = "Telefone:";
            lblEmail.Text = clienteCompleto.Telefone ?? "-";
            pnlDados.Visible = true;

            // 2. Verifica se tem dívida VENCIDA
            bool temDividaVencida = !clienteCompleto.PodeRealizarNovaCompra(false);

            // 3. Verifica se o gerente liberou este cliente AGORA
            bool gerenteLiberouAgora = (_autorizacaoTemporaria && _idClienteAutorizado == clienteCompleto.Id);

            // ==========================================================
            // REGRA 1: VISIBILIDADE DO BOTÃO PAGAR
            // ==========================================================
            if (temDividaVencida)
            {
                btnPagarDivida.Visible = true;
            }
            else
            {
                btnPagarDivida.Visible = false;
            }

            // ==========================================================
            // REGRA DE STATUS E BLOQUEIO
            // ==========================================================
            if (temDividaVencida && !gerenteLiberouAgora)
            {
                // === BLOQUEADO ===
                lblStatus.Text = "Status: BLOQUEADO (Pendências Vencidas)";
                lblStatus.ForeColor = Color.Red;

                btnCompra.Enabled = false;   // Trava compra
                btnAutorizar.Visible = true; // Mostra gerente

                // --- ALTERAÇÃO AQUI ---
                // Agora o foco vai para o botão pagar assim que o bloqueio é detectado
                btnPagarDivida.Focus();
            }
            else
            {
                // === LIBERADO ===
                if (temDividaVencida && gerenteLiberouAgora)
                {
                    lblStatus.Text = "Status: LIBERADO PELO GERENTE";
                    lblStatus.ForeColor = Color.Blue;
                    btnAutorizar.Visible = false; // Já autorizou
                }
                else
                {
                    // Se não tem dívida vencida (ou pagou tudo)
                    lblStatus.Text = "Status: REGULAR";
                    lblStatus.ForeColor = Color.Green;
                    btnAutorizar.Visible = false;
                }

                btnCompra.Enabled = true; // Destrava compra

                // Se estiver liberado, o foco ideal é no botão de compra
                btnCompra.Focus();
            }
        }


        private void txtPesquisar_Enter(object sender, EventArgs e)
        {

        }

        private void txtPesquisar_Leave(object sender, EventArgs e)
        {

        }

        private void lstPesquisar_Enter(object sender, EventArgs e)
        {

        }

        private void lstPesquisar_Leave(object sender, EventArgs e)
        {

        }

        private void lstPesquisar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {

            CadastroCliente c = CadastroCliente.GetInstance();

            // Remove event handler antigo para garantir que não duplique
            c.FormClosed -= CadastroCliente_FormClosed;

            // Adiciona o novo event handler
            c.FormClosed += CadastroCliente_FormClosed;

            c.MdiParent = MdiParent;
            c.BringToFront();
            c.WindowState = FormWindowState.Normal;
            c.Show();
        }

        private void CadastroCliente_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // Chama o método que busca os dados no banco e atualiza a tela
            UpdateListClientes();
        }

        private void btnConfirmar_Click(object sender, EventArgs e) //btnAutorizar
        {
            if (lstPesquisar.SelectedItem == null) return;
            Cliente clienteSelecionado = (Cliente)lstPesquisar.SelectedItem;

            using (var auth = new AutorizacaoGerente())
            {
                auth.ShowDialog();

                if (auth.Autorizado)
                {
                    // GERENTE AUTORIZOU
                    MessageBox.Show("Liberação concedida pelo Gerente!", "Autorizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _autorizacaoTemporaria = true;
                    _idClienteAutorizado = clienteSelecionado.Id;

                    Confirmar(); // Atualiza a tela para liberar o botão de compra
                }
                else
                {
                    // GERENTE NEGOU OU FECHOU A JANELA
                    // REGRA 2: "Se o gerente negar, entao o foco seria no botao quitar divida"
                    MessageBox.Show("Autorização negada. Regularize as pendências para continuar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (btnPagarDivida.Visible)
                    {
                        btnPagarDivida.Focus();
                    }
                }
            }
        }

        private void btnPagarDivida_Click(object sender, EventArgs e)
        {
            if (lstPesquisar.SelectedItem == null) return;

            // Pegamos o ID do cliente selecionado na lista
            Cliente clienteDaLista = (Cliente)lstPesquisar.SelectedItem;

            // Abre a tela de pagamento passando o ID
            using (var formPagamento = new QuitarDivida(clienteDaLista.Id))
            {
                formPagamento.ShowDialog(); // O código para aqui e espera pagar

                // REGRA 3: "a lista deve atualizar automaticamente e sair de bloqueado para regular"
                // Ao chamar Confirmar() de novo, ele vai no banco, vê que a dívida sumiu
                // e cairá no 'else' do status, ficando REGULAR (Verde).
                Confirmar();
            }
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (this.Visible)
            {
                // 1. Limpa o texto da pesquisa
                txtPesquisar.Text = ""; // Usa .Text = "" para garantir disparo de evento se possível

                // 2. FORÇA O RECARREGAMENTO DA LISTA COMPLETA
                // Isso garante que a lista apareça cheia mesmo se o evento TextChanged falhar
                UpdateListClientes();

                // 3. Garante que a lista fique visível se tiver itens
                if (lstPesquisar.Items.Count > 0)
                {
                    lstPesquisar.Visible = true;
                }

                // 4. Limpa seleção e esconde painel de dados
                lstPesquisar.ClearSelected();
                pnlDados.Visible = false;

                // 5. Reseta variáveis de memória
                _autorizacaoTemporaria = false;
                _idClienteAutorizado = 0;

                // 6. Reseta botões
                if (btnCompra != null) btnCompra.Enabled = true;
                if (btnAutorizar != null) btnAutorizar.Visible = false;

                // Se btnPagarDivida existe, esconde ele
                // Nota: Assumindo que você criou o botão 'btnPagarDivida' no Designer ou como campo da classe
                if (btnPagarDivida != null) btnPagarDivida.Visible = false;

                // 7. Foco
                txtPesquisar.Focus();
            }
        }
    }
}
