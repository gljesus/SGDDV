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

namespace TrabalhoGgM
{
    public partial class FormRelatorioUsuarios : Form
    {
        public FormRelatorioUsuarios()
        {
            InitializeComponent();
            CarregarUsuarios();
        }
        private void CarregarUsuarios()
        {
            lstUsuarios.Items.Clear();

            using (var db = new Repository())
            {
                var usuarios = db.Usuarios
                    .Include(u => u.Credencial)
                    .ToList();

                lstUsuarios.Items.Add("NOME                    | TELEFONE               | EMAIL             | PERFIL            | ÚLTIMO ACESSO");
                lstUsuarios.Items.Add(new string('-', 100));

                foreach (var u in usuarios)
                {
                    string perfil = u.Credencial?.Gerente == true ? "Gerente" : "Usuario";
                    string ultimoAcesso = u.Credencial?.UltimoAcesso.ToString("dd/MM/yyyy HH:mm") ?? "—";

                    lstUsuarios.Items.Add(
                        $"{u.Nome,-30} | {u.Telefone,-13} | {u.Email,-25} | {perfil,-8} | {ultimoAcesso}"
                    );
                }
            }
        }

    }
}

