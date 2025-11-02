using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using System.Linq;

namespace Trabalho
{
    public partial class Venda : Form
    {

        private static Venda? _instance;

        private Compra? _novaCompra;

        private decimal _valorBrutoCompra = 0.00m;

        #region DataSource

        private BindingList<Produto>? _produto;

        private BindingList<Categoria>? _categoria;

        public void UpdateListCategoria()
        {

           
            List<Categoria> lista;

            lista = CategoriaRepository.FindAll() ?? new List<Categoria>();

            // Se não tem nada na lista
            if (_categoria == null)
                _categoria = new BindingList<Categoria>();

            // Limpa a lista existente
            _categoria.Clear();

            _categoria.Add(new Categoria() { Nome = "Todas" });

            // Adiciona os itens atualizados
            foreach (Categoria c in lista)
            {
                _categoria.Add(c);
            }
        }

        public void UpdateListProdutos()
        {
            List<Produto> lista;

            if (txtPesquisar.Text.Trim() == "")
            {
                lista = ProdutoRepository.FindAllWithCategoria() ?? new List<Produto>();
            }
            else
            {
                lista = ProdutoRepository
                    .FindByParcialNameWithCategoria(txtPesquisar.Text.Trim()) ?? new List<Produto>();
            }

            // Se não tem nada na lista
            if (_produto == null)
                _produto = new BindingList<Produto>();

            // Limpa a lista existente
            _produto.Clear();

            // Filtra pela categoria selecionada
            Categoria c = (Categoria)cboCategoria.SelectedItem!;

            if (c.Nome != "Todas" && c != null)
            {
                lista = lista
                    .Where(p => p.Categoria != null
                    && p.Categoria.Nome == c.Nome).ToList();
            }

            // Adiciona os itens atualizados
            foreach (Produto p in lista)
            {
                _produto.Add(p);
            }
        }

        #endregion



        public Venda(Cliente cliente)
        {
            InitializeComponent();

            Usuario usuarioAtual = Sistema.GetInstance(null).UsuarioLogado;

            // VERIFICAÇÃO DE PERMISSÃO:
            // Permite se for Vendedor OU se for Gerente (verificando a credencial)
            bool ehVendedor = usuarioAtual is Vendedor;
            bool ehGerente = usuarioAtual.Credencial != null && usuarioAtual.Credencial.Gerente;
            bool ehOperadorCaixa = usuarioAtual is OperadorCaixa ||
                       (usuarioAtual.Credencial != null && usuarioAtual.Credencial.OperadorCaixa);

            if (!ehVendedor && !ehGerente && !ehOperadorCaixa)
            {
                MessageBox.Show("O utilizador logado não tem permissão para realizar vendas.", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            _novaCompra = new Compra()
            {
                Cliente = cliente,
                Inicio = DateTime.Now,
                Usuario = usuarioAtual // Associa ao Usuário genérico (funciona para ambos)
            };

            ConfigurarGrade();
            AtualizarGrade();

            UpdateListCategoria();
            cboCategoria.DataSource = _categoria;

            cboCategoria.DisplayMember = "Nome"; // Diz para mostrar a propriedade 'Nome'
            cboCategoria.ValueMember = "Id";

            UpdateListProdutos();

            lstPesquisar.DataSource = _produto;
            lstPesquisar.DisplayMember = "Nome";
        }
        public static Venda GetInstance(Cliente cliente)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new Venda(cliente);
            }

            return _instance;
        }

        private void CalcularNovoTotal()
        {
            // Verifica se o controle numDesconto tem texto
            if (string.IsNullOrWhiteSpace(numDesconto.Text))
            {
                // Se estiver vazio, o preço total é o valor bruto.
                lblPreco.Text = _valorBrutoCompra.ToString("C2");
                return;
            }

            // 1. Tenta converter o texto do desconto para decimal
            if (!decimal.TryParse(numDesconto.Text, out decimal porcentagemDesconto))
            {
                // Se a conversão falhar (texto inválido), ignora o cálculo
                return;
            }

            // 2. Limita a porcentagem (opcional, mas recomendado para evitar descontos absurdos)
            if (porcentagemDesconto < 0) porcentagemDesconto = 0;
            if (porcentagemDesconto > 100) porcentagemDesconto = 100; // Limita a 100%

            // 3. Calcula o fator de desconto (ex: 1% -> 0.01)
            decimal fatorDesconto = porcentagemDesconto / 100.0m;

            // 4. Calcula o novo total
            decimal novoTotal = _valorBrutoCompra * (1.0m - fatorDesconto);

            // 5. Atualiza o label do preço total
            lblPreco.Text = novoTotal.ToString("C2");
        }

        private void ConfigurarGrade()
        {
            lsvProdutos.Columns.Add("Código:", 60);
            lsvProdutos.Columns.Add("Nome:", 225);
            lsvProdutos.Columns.Add("Categoria:", 150);
            lsvProdutos.Columns.Add("Quantidade:", 100);
            lsvProdutos.Columns.Add("Preço (R$):", 80);
            lsvProdutos.Columns.Add("SubTotal (R$):", 100);

            lsvProdutos.View = View.Details;
            lsvProdutos.FullRowSelect = true;
            lsvProdutos.GridLines = true;
            lsvProdutos.MultiSelect = false;

            // Evita que o usuário redimensione as colunas


            //AtualizarGrade
        }

        private void AtualizarGrade()
        {
            // 1. Limpa a lista visual
            lsvProdutos.Items.Clear();

            // 2. Reconstrói a lista item por item
            foreach (Item i in _novaCompra!.Itens!)
            {
                Produto p = ProdutoRepository.FindByIdWithCategoria(i.ProdutoId)!;

                ListViewItem item = new ListViewItem(new string[] {
            p.Id.ToString(),
            p.Nome!,
            p.Categoria != null ? p.Categoria.Nome!.ToString() : "Sem Categoria",
            i.Quantidade.ToString(),
            p.Preco.ToString("C2"),
            i.CalcularTotal().ToString("C2")
        });

                lsvProdutos.Items.Add(item);
            }

            // --- AQUI ESTÁ A CORREÇÃO ---
            // Coloque este código FORA do foreach (depois da chave '}')
            // Se o seu label tiver outro nome (ex: label1), troque "lblTotal" pelo nome dele.
            lblPreco.Text = _novaCompra.CalcularTotal().ToString("C2");
        }

        private void lsvProdutos_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            // Cancela qualquer tentativa de mudança de largura feita pelo usuário
            e.Cancel = true;
            // Garante que o novo valor não seja aplicado
            e.NewWidth = lsvProdutos.Columns[e.ColumnIndex].Width;
        }

        private void Venda_SizeChanged(object sender, EventArgs e)
        {

        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (lstPesquisar.SelectedItem == null)
                return;

            // Obtém o produto selecionado para fazer as verificações
            Produto produtoSelecionado = (Produto)lstPesquisar.SelectedItem!;

            // =========================================================================
            // ETAPA 1: CALCULAR QUANTIDADE TOTAL
            // =========================================================================

            // Quanto o usuário quer adicionar agora?
            uint quantidadeSolicitada = (uint)numQuantidade.Value;

            // O item já existe no carrinho? Se sim, temos que somar com o que já está lá
            // para validar o estoque total corretamente.
            Item? itemNoCarrinho = _novaCompra!.Itens!
                .FirstOrDefault(i => i.ProdutoId == produtoSelecionado.Id);

            if (itemNoCarrinho != null)
            {
                quantidadeSolicitada += itemNoCarrinho.Quantidade;
            }

            // =========================================================================
            // ETAPA 2: VERIFICAÇÃO DE ESTOQUE MÍNIMO (LÓGICA CORRIGIDA)
            // =========================================================================

            // Calculamos quanto sobraria no estoque SE a venda fosse feita
            long estoqueFinalPrevisivel = (long)produtoSelecionado.Estoque - (long)quantidadeSolicitada;

            // Se o que sobrar for MENOR que o permitido (Estoque Mínimo), bloqueamos.
            if (estoqueFinalPrevisivel < produtoSelecionado.EstoqueMinimo)
            {
                // Calcula quantas peças o cliente pode levar no máximo sem quebrar a regra
                long maximoPermitido = (long)produtoSelecionado.Estoque - (long)produtoSelecionado.EstoqueMinimo;

                // Segurança para não exibir valor negativo se o estoque já estiver zoado
                if (maximoPermitido < 0) maximoPermitido = 0;

                MessageBox.Show($"Não é possível adicionar o item.\n" +
                                $"O estoque não pode ficar abaixo do mínimo definido.\n\n" +
                                $"Estoque Atual: {produtoSelecionado.Estoque}\n" +
                                $"Mínimo Obrigatório: {produtoSelecionado.EstoqueMinimo}\n" +
                                $"Restante após venda seria: {estoqueFinalPrevisivel}\n\n" +
                                $"Você pode vender no máximo: {maximoPermitido} unidades.",
                    "Restrição de Estoque Mínimo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return; // PARE O CÓDIGO AQUI. Não adiciona nada.
            }

            // =========================================================================
            // ETAPA 3: VERIFICAÇÃO DE GERENTE (DESCONTO)
            // =========================================================================

            // Verifica se o desconto aplicado neste item é maior que 5%
            if (numDesconto.Value > 5)
            {
                // Pergunta se quer chamar o gerente
                DialogResult resposta = MessageBox.Show(
                    $"Você está tentando aplicar {numDesconto.Value}% de desconto.\nIsso requer autorização do gerente.\n\nDeseja solicitar agora?",
                    "Autorização Necessária",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resposta == DialogResult.Yes)
                {
                    // Abre a janela de senha
                    using (var formAuth = new AutorizacaoGerente())
                    {
                        formAuth.ShowDialog(); // O código PAUSA aqui até fechar a janela

                        // Se a janela fechou e NÃO foi autorizado
                        if (formAuth.Autorizado == false)
                        {
                            MessageBox.Show("Autorização negada. O item não será adicionado.", "Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return; // PARE O CÓDIGO AQUI! O item não é adicionado.
                        }
                    }
                }
                else
                {
               
                    return; 
                }
            }

            
            //ADIÇÃO DO ITEM 
            

            if (itemNoCarrinho != null)
            {
                // Se já existe, apenas soma a quantidade (a validação de estoque já passou)
                itemNoCarrinho.Quantidade += (UInt32)numQuantidade.Value;
            }
            else
            {
                // Se não existe, cria um novo item na lista de compras
                _novaCompra!.Itens!.Add(new Item()
                {
                    Quantidade = (UInt32)numQuantidade.Value,
                    PrecoUnitario = produtoSelecionado.Preco,
                    ProdutoId = produtoSelecionado.Id,
                    CompraId = _novaCompra.Numero,
                    Desconto = (Decimal)(numDesconto.Value / 100)
                });
            }

            // Reseta a interface para o próximo item
            cboCategoria.SelectedIndex = 0;   // Volta categoria para "Todas" (ou a primeira)
            txtPesquisar.Clear();             // Limpa pesquisa
            lstPesquisar.ClearSelected();     // Tira a seleção da lista
            numQuantidade.Value = 1;          // Reseta quantidade pra 1

            AtualizarGrade(); 
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            UpdateListProdutos();
        }

        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateListProdutos();
        }

        private void numDesconto_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lsvProdutos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvProdutos.SelectedItems.Count == 0) return;

           
            string idString = lsvProdutos.SelectedItems[0].Text;
            UInt64 id = UInt64.Parse(idString);

           
            Item item = _novaCompra.Itens.FirstOrDefault(i => i.ProdutoId == id);

            if (item != null)
            {
                // PARTE DA QUANTIDADE 
                numQuantidade.ValueChanged -= numQuantidade_ValueChanged;

                numQuantidade.Value = item.Quantidade;

                numQuantidade.ValueChanged += numQuantidade_ValueChanged;


                //  PARTE DO DESCONTO 
              
                numDesconto.ValueChanged -= numDesconto_ValueChanged_1;

               
                numDesconto.Value = (decimal)(item.Desconto * 100);

                numDesconto.ValueChanged += numDesconto_ValueChanged_1;
            }
        }

        private void numQuantidade_ValueChanged(object sender, EventArgs e)
        {
            if (lsvProdutos.SelectedItems.Count > 0)
            {
                //  Descobre qual produto estamos editando
                string idString = lsvProdutos.SelectedItems[0].Text;
                UInt64 id = UInt64.Parse(idString);

                Item item = _novaCompra.Itens.FirstOrDefault(i => i.ProdutoId == id);

                if (item != null)
                {
                    //  Atualiza a quantidade no objeto real
                    item.Quantidade = (uint)numQuantidade.Value;

                    //  Atualiza a tela (isso vai limpar a seleção visualmente)
                    AtualizarGrade();

                    //  Seleciona o item de volta para você continuar clicando
                    foreach (ListViewItem lvItem in lsvProdutos.Items)
                    {
                        if (lvItem.Text == idString)
                        {
                            lvItem.Selected = true;
                            lvItem.EnsureVisible(); // Garante que a rolagem acompanhe
                            lsvProdutos.Select();   // foco para a lista
                            break;
                        }
                    }
                }
            }
            else
            {
               
                if (numDesconto.Value > 5)
                {
                    
                }
            }
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            //  Verifica se tem algum item selecionado na lista visual
            if (lsvProdutos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um item na lista para remover.");
                return;
            }

            
            string idString = lsvProdutos.SelectedItems[0].Text;
            UInt64 id = UInt64.Parse(idString);

            
            Item? itemParaRemover = _novaCompra!.Itens!
                .FirstOrDefault(i => i.ProdutoId == id);

           
            if (itemParaRemover != null)
            {
                _novaCompra.Itens.Remove(itemParaRemover);
            }

            // 5. Limpa os campos de quantidade para evitar confusão
            numQuantidade.Value = 1;
            numQuantidade.ValueChanged -= numQuantidade_ValueChanged; // Pausa evento para não dar erro
            lstPesquisar.ClearSelected();
            numQuantidade.ValueChanged += numQuantidade_ValueChanged; // Retoma evento

            // 6. Atualiza a grade e o preço total
            AtualizarGrade();
        }

        private void numDesconto_ValueChanged_1(object sender, EventArgs e)
        {
            if (lsvProdutos.SelectedItems.Count > 0)
            {
                // Descobre qual produto estamos editando
                string idString = lsvProdutos.SelectedItems[0].Text;
                UInt64 id = UInt64.Parse(idString);

                Item item = _novaCompra.Itens.FirstOrDefault(i => i.ProdutoId == id);

                if (item != null)
                {
                    // VERIFICAÇÃO DE GERENTE 
                    if (numDesconto.Value > 5)
                    {
                        
                    }

                    //.Atualiza o desconto no item real
                    // Lembra de dividir por 100 (10 virar 0.10)
                    item.Desconto = (decimal)(numDesconto.Value / 100);

                    //  Atualiza a grade para mostrar o novo subtotal com desconto
                    AtualizarGrade();

                    //  Mantém a seleção
                    foreach (ListViewItem lvItem in lsvProdutos.Items)
                    {
                        if (lvItem.Text == idString)
                        {
                            lvItem.Selected = true;
                            lsvProdutos.Select();
                            break;
                        }
                    }
                }
            }
        }

        private void numDesconto_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                
                e.SuppressKeyPress = true;

               
                btnAdicionar_Click(sender, e);
            }
        }

        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            //  Verifica se tem itens
            if (_novaCompra.Itens.Count == 0)
            {
                MessageBox.Show("Adicione itens à venda antes de finalizar.");
                return;
            }

            // 2. Calcula total
            decimal valorFinal = _novaCompra.CalcularTotal();

            // 3. Abre a janela de Pagamento
            using (var formPag = new PagamentoVenda(valorFinal))
            {
                formPag.ShowDialog(); // 

                if (formPag.PagamentoConfirmado)
                {
                    
                    SalvarVendaNoBanco(formPag.ListaParcelas);
                }
            }
        }

        private void SalvarVenda()
        {
            
        }

        private void Venda_Load(object sender, EventArgs e)
        {

        }

        private void SalvarVendaNoBanco(List<Pagamento> pagamentosParaSalvar)
        {
            try
            {
                using (var db = new Repository())
                {
                    _novaCompra.Efetivacao = DateTime.Now;

                    //  Re-vincular Cliente
                    if (_novaCompra.Cliente != null)
                    {
                        var clienteDb = db.Clientes.Find(_novaCompra.Cliente.Id);
                        if (clienteDb != null) _novaCompra.Cliente = clienteDb;
                    }

                    //  Re-vincular Usuário
                    if (_novaCompra.Usuario != null)
                    {
                        var usuarioDb = db.Usuarios.Find(_novaCompra.Usuario.Id);

                        if (usuarioDb != null)
                        {
                            _novaCompra.Usuario = usuarioDb;

                            

                            //  Calcula a comissão SEMPRE (para ficar registado na venda)
                            decimal totalVenda = _novaCompra.CalcularTotal();
                            decimal valorComissao = totalVenda * 0.01m; // 1%

                            _novaCompra.Comissao = valorComissao; // Grava no banco na tabela Compra

                            //  Só adiciona ao saldo pessoal SE for Vendedor
                            if (usuarioDb is Vendedor vendedorDb)
                            {
                                vendedorDb.ComissaoAcumulada += valorComissao;
                            }
                        }
                    }

                    //  Pagamentos
                    if (_novaCompra.Pagamentos == null) _novaCompra.Pagamentos = new List<Pagamento>();
                    _novaCompra.Pagamentos.Clear();
                    _novaCompra.Pagamentos.AddRange(pagamentosParaSalvar);

                    //  Estado da Venda
                    bool tudoPago = _novaCompra.Pagamentos.All(p => p.DataPagamento != null);
                    _novaCompra.Estado = tudoPago ? Estado.CONCLUIDA : Estado.PENDENTE;

                    //  Salvar Compra
                    if (_novaCompra.Id == 0)
                        db.Compras.Add(_novaCompra);
                    else
                        db.Compras.Update(_novaCompra);

                    //  Atualizar Estoque
                    foreach (var item in _novaCompra.Itens)
                    {
                        var produtoDb = db.Produtos.Find(item.ProdutoId);
                        if (produtoDb != null)
                        {
                            if (produtoDb.Estoque >= item.Quantidade)
                                produtoDb.Estoque -= (uint)item.Quantidade;
                            else
                                produtoDb.Estoque = 0;
                        }
                    }

                    db.SaveChanges();
                }

                MessageBox.Show("Venda realizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                string erroMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("ERRO AO SALVAR:\n" + erroMsg, "Erro no Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdicionar_KeyUp(object sender, KeyEventArgs e)
        {
           
        }
    }
}

