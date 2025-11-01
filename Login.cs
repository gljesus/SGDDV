namespace TrabalhoGgM
{
    public partial class Login : Form
    {
        private Usuario _usuario;

        private static Login _instance;

        private Login()
        {
            InitializeComponent();
        }


        public static Login GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Login();
            }
            return _instance;
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        #region Nao mexer
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            //if (txtUsuario.Text.Trim() == "")
            //{
            //    lblAviso.Visible = true;
            //    txtUsuario.Focus();
            //    txtUsuario.SelectAll();
            //}
            //else
            //{
            //    Usuario p = new Usuario();
            //    p.Nome = txtUsuario.Text;
            //    //UsuarioRepository.SaveOrUpdate(p);
            //    txtUsuario.Focus();
            //    txtUsuario.SelectAll();
            //    //txtUsuario.Cut();
            //}
        }
        #endregion

        private void txtUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
                txtSenha.SelectAll();
            }

            lblAviso.Visible = false;


        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtUsuario.Focus();
                foreach (Credencial aux in CredencialRepository.FindAllWithUsuario())
                {
                    if (txtUsuario.Text == aux.Nome && Credencial.ComputeSHA256(txtSenha.Text, Credencial.SALT) == aux.Senha)
                    {
                        txtUsuario.Clear();
                        txtSenha.Clear();
                        Sistema.GetInstance(aux.Usuario).Show();
                        Hide();
                        break;
                    }
                    else
                    {
                        lblAviso.Visible = true;
                    }

                }

                txtUsuario.Clear();
                txtSenha.Clear();
            }
        }


        private Usuario GetUsuarioByLogin(string login)
        {
            using (var context = new Repository())
            {
                return context.Usuarios.FirstOrDefault(u => u.Credencial.Nome == login);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
