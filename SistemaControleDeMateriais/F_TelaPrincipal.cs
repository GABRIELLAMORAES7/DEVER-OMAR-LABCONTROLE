using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SistemaControleDeMateriais
{
    public partial class F_TelaPrincipal : Form
    {

        public string usuarioLogado;

        public F_TelaPrincipal(string n)
        {
            InitializeComponent();

            lblNome.Text = n;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("Deseja realmente sair?",
           "Sair",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                F_TelaLogin tp = new F_TelaLogin();
                tp.Show();
                this.Hide();
            }
        }

        private void btnControleMovimentacoes_Click(object sender, EventArgs e)
        {
            F_TelaMovimentacoes tp = new F_TelaMovimentacoes();
            tp.Show();
            this.Hide();
        }

        private void btnCadastroMateriais_Click(object sender, EventArgs e)
        {
            F_TelaCadastroMateriais tp = new F_TelaCadastroMateriais();
            tp.Show();
            this.Hide();
        }
    }
}
