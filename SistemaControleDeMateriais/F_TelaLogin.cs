using MySql.Data.MySqlClient;

namespace SistemaControleDeMateriais
{
    public partial class F_TelaLogin : Form
    {
        string linhaConexao = "server=localhost;database=labcontrole_db;uid=root;pwd=''";
        public F_TelaLogin()
        {
            InitializeComponent();
        }
        private void login()
        {
            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text;

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "SELECT nome FROM t_usuarios WHERE login = @login AND senha = @senha";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", senha);

                    conexao.Open();

                    using (MySqlDataReader leitor = cmd.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            string nomeUsuario = leitor["nome"].ToString();


                            MessageBox.Show("Seja Bem-vindo, " + nomeUsuario + "!");
                            this.Hide();

                            F_TelaPrincipal tp = new F_TelaPrincipal(nomeUsuario);
                            tp.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Login ou senha inválidos!");
                        }
                    }
                }
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            login();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
