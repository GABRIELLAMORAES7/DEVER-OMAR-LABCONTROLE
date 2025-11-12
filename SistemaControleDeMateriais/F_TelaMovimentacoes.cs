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
    public partial class F_TelaMovimentacoes : Form
    {
        string linhaConexao = "server=localhost;database=labcontrole_db;uid=root;pwd=''";

        private int idSelecionado = -1;
        private string UsuarioLogado;
        public F_TelaMovimentacoes()
        {
            InitializeComponent();
            carregarDados();
        }

        private void carregarDados()
        {
            using (var conexao = new MySqlConnection(linhaConexao))
            {
                string sql = "SELECT * FROM t_materiais";
                var da = new MySqlDataAdapter(sql, conexao);
                var dt = new DataTable();
                da.Fill(dt);
                dtgDados.DataSource = dt;
            }
        }

        private void dtgDados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgDados.Rows[e.RowIndex];
                idSelecionado = Convert.ToInt32(row.Cells["id"].Value);
                txtNome.Text = row.Cells["nome"].Value.ToString();
                txtQuantidade.Text = row.Cells["quantidade"].Value.ToString();
            }
        }

        private void estoque()
        {
            if (dtgDados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um material");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int quantidade) || quantidade <= 0)
            {
                MessageBox.Show("Digite uma quantidade válida");
                return;
            }

            if (!rdbEntrada.Checked && !rdbSaida.Checked)
            {
                MessageBox.Show("Selecione o tipo de movimentação");
                return;
            }

            DataGridViewRow row = dtgDados.SelectedRows[0];
            int idMaterial = Convert.ToInt32(row.Cells["id"].Value);
            int idUsuario = Convert.ToInt32(row.Cells["id"].Value);
            int estoqueAtual = Convert.ToInt32(row.Cells["quantidade"].Value);
            string tipo = rdbEntrada.Checked ? "Entrada" : "Saída";
            string materialNome = row.Cells["nome"].Value.ToString();
            int estoqueMinimo = Convert.ToInt32(row.Cells["minimo"].Value);

            using (MySqlConnection conexao = new MySqlConnection(linhaConexao))
            {

                try
                {
                    conexao.Open();

                    int novoEstoque = estoqueAtual;
                    if (tipo == "Entrada")
                    {
                        novoEstoque += quantidade;
                    }
                    else
                    {
                        if (quantidade > estoqueAtual)
                        {
                            MessageBox.Show("Estoque insuficiente!");
                            conexao.Close();
                            return;
                        }
                        novoEstoque -= quantidade;
                    }

                    string sql = @"INSERT INTO t_movimentacoes 
                            (id_material, id_usuario, tipo_movimentacao, quantidade, data_movimentacao) 
                            VALUES (@id_material, @id_usuario, @tipo, @quantidade, NOW())";

                    MySqlCommand cmdMov = new MySqlCommand(sql, conexao);
                    cmdMov.Parameters.AddWithValue("@id_material", idMaterial);
                    cmdMov.Parameters.AddWithValue("@id_usuario", idUsuario);
                    cmdMov.Parameters.AddWithValue("@tipo", tipo);
                    cmdMov.Parameters.AddWithValue("@quantiade", quantidade);
                    cmdMov.ExecuteNonQuery();

                    string sqlEstoque = "UPDATE t_materials SET quantidade = @quant WHERE id = @id";
                    MySqlCommand cmdEstoque = new MySqlCommand(sqlEstoque, conexao);
                    cmdEstoque.Parameters.AddWithValue("@quant", novoEstoque);
                    cmdEstoque.Parameters.AddWithValue("@id", idMaterial);
                    cmdEstoque.ExecuteNonQuery();

                    conexao.Close();

                    MessageBox.Show($"{tipo} registrada com sucesso!\nNovo estoque: {novoEstoque}");

                    if (novoEstoque < estoqueMinimo)
                    {
                        MessageBox.Show($"ALERTA: {materialNome} abaixo do mínimo!\nEstoque: {novoEstoque}\nMínimo: {estoqueMinimo}",
                                      "Alerta de Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    carregarDados();
                    txtQuantidade.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                    conexao.Close();
                }
            }

        }

        private void btnMovimentacao_Click(object sender, EventArgs e)
        {
            estoque();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_TelaPrincipal tp = new F_TelaPrincipal(UsuarioLogado);
            tp.Show();
            this.Hide();
        }
    }
}
