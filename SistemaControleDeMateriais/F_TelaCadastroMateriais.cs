using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaControleDeMateriais
{
    public partial class F_TelaCadastroMateriais : Form
    {
        string linhaConexao = "server=localhost;database=labcontrole_db;uid=root;pwd=''";

        private string UsuarioLogado;
        private int idSelecionado = -1;
        public F_TelaCadastroMateriais()
        {
            InitializeComponent();
            TabelaMateriais();
        }


        private void TabelaMateriais()
        {
            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "SELECT * FROM t_materiais ORDER BY id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    conexao.Open();

                    DataTable dt = new DataTable();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    dtgDadosMateriais.DataSource = dt;
                }
            }
        }

        private void BuscarMateriais()
        {
            string termoBusca = txtBuscar.Text.Trim();

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = @"SELECT * FROM t_materiais 
                              WHERE nome LIKE @termo 
                                 OR tipo LIKE @termo 
                                 OR unidade_medida LIKE @termo
                              ORDER BY id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@termo", $"%{termoBusca}%");

                    conexao.Open();

                    DataTable dt = new DataTable();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    dtgDadosMateriais.DataSource = dt;

                    if (dt.Rows.Count == 0 && !string.IsNullOrEmpty(termoBusca))
                    {
                        MessageBox.Show("Nenhum material encontrado com o id buscado.", "Busca",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void CadastrarMateriais()
        {
            string nome = txtNome.Text.Trim();
            string tipo = txtTipo.Text.Trim();
            string quantidade = txtQuantidade.Text.Trim();
            string quantidadeMinima = txtMinimo.Text.Trim();
            string unidadeMedida = txtUnidadeMedida.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(tipo))
            {
                MessageBox.Show("Preencha nome e tipo!");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "INSERT INTO t_materiais (nome, tipo, quantidade, minimo, unidade_medida) " +
                     "VALUES (@nome, @tipo, @quantidade, @minimo, @unidade_medida)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@quantidade", quantidade);
                    cmd.Parameters.AddWithValue("@minimo", quantidadeMinima);
                    cmd.Parameters.AddWithValue("@unidade_medida", unidadeMedida);

                    conexao.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Material cadastrado com sucesso!");

                    txtNome.Clear();
                    txtTipo.Clear();
                    txtQuantidade.Clear();
                    txtMinimo.Clear();
                    txtUnidadeMedida.Clear();


                    TabelaMateriais();
                }
            }
        }

        private void EditarMateriais()
        {
            if (dtgDadosMateriais.CurrentRow == null)
            {
                MessageBox.Show("Selecione um material para editar!");
                return;
            }

            int id = Convert.ToInt32(dtgDadosMateriais.CurrentRow.Cells["id"].Value);

            string nome = txtNome.Text.Trim();
            string tipo = txtTipo.Text.Trim();
            string quantidade = txtQuantidade.Text.Trim();
            string quantidadeMinima = txtMinimo.Text.Trim();
            string unidadeMedida = txtUnidadeMedida.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(tipo))
            {
                MessageBox.Show("Preencha nome e tipo!");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {
                string sql = @"UPDATE t_materiais 
                      SET nome = @nome, tipo = @tipo, quantidade = @quantidade, 
                          minimo = @minimo, unidade_medida = @unidade_medida 
                      WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@tipo", tipo);
                    cmd.Parameters.AddWithValue("@quantidade", quantidade);
                    cmd.Parameters.AddWithValue("@minimo", quantidadeMinima);
                    cmd.Parameters.AddWithValue("@unidade_medida", unidadeMedida);
                    cmd.Parameters.AddWithValue("@id", id);

                    conexao.Open();
                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Material editado com sucesso!");
                        TabelaMateriais();

                        txtNome.Clear();
                        txtTipo.Clear();
                        txtQuantidade.Clear();
                        txtMinimo.Clear();
                        txtUnidadeMedida.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao editar material!");
                    }
                }
            }
        }

        private void ExcluirMateriais()
        {
            if (dtgDadosMateriais.CurrentRow == null)
            {
                MessageBox.Show("Selecione um material para excluir!");
                return;
            }

            int id = Convert.ToInt32(dtgDadosMateriais.CurrentRow.Cells["id"].Value);
            string nome = dtgDadosMateriais.CurrentRow.Cells["nome"].Value.ToString();

            DialogResult resultado = MessageBox.Show($"Tem certeza que deseja excluir o material '{nome}'?",
                                                   "Confirmação de Exclusão",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
                {
                    string sql = "DELETE FROM t_materiais WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        conexao.Open();
                        int linhasAfetadas = cmd.ExecuteNonQuery();

                        if (linhasAfetadas > 0)
                        {
                            MessageBox.Show("Material excluído com sucesso!");
                            TabelaMateriais();
                        }
                        else
                        {
                            MessageBox.Show("Erro ao excluir material!");
                        }
                    }
                }
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            CadastrarMateriais();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarMateriais();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            ExcluirMateriais();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_TelaPrincipal tp = new F_TelaPrincipal(UsuarioLogado);
            tp.Show();
            this.Hide();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarMateriais();
        }

        private void dtgDadosMateriais_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgDadosMateriais.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id"].Value);
                txtNome.Text = row.Cells["nome"].Value.ToString();
                txtTipo.Text = row.Cells["tipo"].Value.ToString();
                txtUnidadeMedida.Text = row.Cells["unidade_medida"].Value.ToString();
                txtMinimo.Text = row.Cells["minimo"].Value.ToString();
                txtQuantidade.Text = row.Cells["quantidade"].Value.ToString();
            }
        }
    }
}
