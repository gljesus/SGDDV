namespace Trabalho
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
            if (lblAviso.Visible)
            {
                lblAviso.Visible = false;
            }


            if (e.KeyCode != Keys.Enter)
            {
                return;
            }


            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                lblAviso.Visible = true;
                txtSenha.Clear();
                txtUsuario.Focus();
                txtUsuario.SelectAll();
                return;
            }


            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                lblAviso.Visible = true;
                txtSenha.Clear();
                txtUsuario.Focus();
                txtUsuario.SelectAll();
                return;
            }

            bool loginSucesso = false;
            Usuario usuarioLogado = null;
            string senhaCriptografada = Credencial.ComputeSHA256(txtSenha.Text, Credencial.SALT);

            // Verificamo todos os usuários
            foreach (Credencial aux in CredencialRepository.FindAllWithUsuario())
            {
                if (txtUsuario.Text == aux.Nome && senhaCriptografada == aux.Senha)
                {

                    loginSucesso = true;
                    usuarioLogado = aux.Usuario;
                    break;
                }
            }

            if (loginSucesso)
            {

                txtUsuario.Clear();
                txtSenha.Clear();
                Sistema.GetInstance(usuarioLogado).Show();
                Hide();
            }
            else
            {

                lblAviso.Visible = true;
                txtSenha.Clear();
                txtUsuario.Focus();
                txtUsuario.SelectAll();
            }
        }


        private Usuario GetUsuarioByLogin(string login)
        {
            using (var context = new Repository())
            {
                return context.Usuarios.FirstOrDefault(u => u.Credencial.Nome == login);
            }
        }

        #region Clicks errados
        private void Login_VisibleChanged(object sender, EventArgs e)
        {

        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        #endregion
        private void Login_VisibleChanged_1(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }
    }
}
