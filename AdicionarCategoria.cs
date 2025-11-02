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
    public partial class AdicionarCategoria : Form
    {
        private Categoria _categoriaParaEditar = null;
        public AdicionarCategoria()
        {
            InitializeComponent();

            txtNome.TextChanged += EsconderAvisos;
        }

        public AdicionarCategoria(Categoria categoria) : this()
        {
            _categoriaParaEditar = categoria;

            // Preenche o campo nome automaticamente
            txtNome.Text = categoria.Nome;

            // Muda o título da janela para ficar bonito
            this.Text = "Editar Categoria";
        }

        private void EsconderAvisos(object sender, EventArgs e)
        {
            if (lblAlerta.Visible) lblAlerta.Visible = false;
            if (lblSalvo.Visible) lblSalvo.Visible = false;
            if (lblAlertaCampos.Visible) lblAlertaCampos.Visible = false;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Digite um nome.");
                return;
            }

            try
            {
                // Se for edição, usa o objeto que veio. Se for novo, cria um novo.
                Categoria cat;
                if (_categoriaParaEditar != null)
                {
                    cat = _categoriaParaEditar; // Usa o mesmo ID
                }
                else
                {
                    cat = new Categoria(); // ID será 0 (novo)
                }

                cat.Nome = txtNome.Text;

                // Salva (o repositório deve saber lidar com ID existente)
                CategoriaRepository.Save(cat);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
