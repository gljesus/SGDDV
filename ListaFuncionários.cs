using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Trabalho
{
    public partial class ListaFuncionários : Form
    {
       
        private List<Usuario> _listaUsuariosCache = new List<Usuario>();

        public ListaFuncionários()
        {
            InitializeComponent();
        
            CarregarUsuarios();
        }

        private void CarregarUsuarios()
        {
            lvwUsuarios.Items.Clear();

          
            string termoPesquisa = txtPesquisar.Text;

            using (var db = new Repository())
            {
                var query = db.Usuarios
                    .Include(u => u.Credencial)
                    .AsQueryable(); 

                
                if (!string.IsNullOrWhiteSpace(termoPesquisa))
                {
                   
                    string termoFormatado = termoPesquisa.ToLower().Trim();

                   
                    query = query.Where(u => u.Nome.ToLower().Contains(termoFormatado));
                }

              
                var usuarios = query.ToList();

                foreach (var u in usuarios)
                {
                    
                    string perfil = "Usuario";
                    if (u.Credencial != null)
                    {
                        if (u.Credencial.Gerente) perfil = "Gerente";
                        else if (u.Credencial.Vendedor) perfil = "Vendedor";
                        else if (u.Credencial.OperadorCaixa) perfil = "Op. Caixa";
                    }
                    else
                    {
                        perfil = "Sem Cred.";
                    }

                    string ultimoAcesso = u.Credencial?.UltimoAcesso.ToString("dd/MM/yyyy HH:mm") ?? "—";
                   

                    var item = new ListViewItem(u.Nome);

                    
                    item.SubItems.Add(u.Telefone);
                    item.SubItems.Add(u.Email);
                    item.SubItems.Add(perfil);
                    item.SubItems.Add(ultimoAcesso);

                   
                    item.Tag = u;

                  
                    lvwUsuarios.Items.Add(item);
                }
            }
        }

      
        private void AbrirEdicao()
        {
            if (lvwUsuarios.SelectedItems.Count == 0)
            {
                MessageBox.Show("Por favor, selecione um funcionário na lista para editar.",
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            ListViewItem itemSelecionado = lvwUsuarios.SelectedItems[0];

          
            Usuario usuarioParaEditar = (Usuario)itemSelecionado.Tag;

           
            EditarFuncionário tela = new EditarFuncionário(usuarioParaEditar);

            tela.ShowDialog(); 

           
            CarregarUsuarios(); 
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            AbrirEdicao();
        }

        private void lstUsuarios_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void LstUsuarios_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void lvwUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lvwUsuarios_DoubleClick(object sender, EventArgs e)
        {
           
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            // Verifica se tem exatamente 1 item selecionado
            if (lvwUsuarios.SelectedItems.Count == 0)
            {
                MessageBox.Show("Por favor, selecione um funcionário na lista para excluir.",
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            ListViewItem itemSelecionado = lvwUsuarios.SelectedItems[0];

          
            Usuario usuarioParaExcluir = (Usuario)itemSelecionado.Tag;

            
            DialogResult resultado = MessageBox.Show(
                $"Você tem certeza que deseja excluir o funcionário {usuarioParaExcluir.Nome}?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                using (var db = new Repository())
                {
                    // Procura o usuário no banco de dados usando o ID
                    var usuario = db.Usuarios.Find(usuarioParaExcluir.Id);

                    if (usuario != null)
                    {
                        // Exclui o usuário do banco de dados
                        db.Usuarios.Remove(usuario);
                        db.SaveChanges();  // Salva as alterações no banco de dados
                    }
                    else
                    {
                        MessageBox.Show("Usuário não encontrado no banco de dados.",
                                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }


                CarregarUsuarios();
            }
        }

        private void btnNovoFuncionario_Click(object sender, EventArgs e)
        {
            CadastroFuncionário telaCadastro = new CadastroFuncionário();

            
            telaCadastro.ShowDialog();

           
            CarregarUsuarios();
        }

        private void lblPesquisar_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregarUsuarios();
        }
    }
}