using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace Estoque
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CarregarProdutos(); // chama logo que a tela abre
        }

        private void CarregarProdutos()
        {
            try
            {
                using (var conexao = Database.AbrirConexao())
                {
                    string sql = "SELECT id_produto, nome, preco, quantidade FROM produto ORDER BY id_produto";
                    using (var cmd = new NpgsqlCommand(sql, conexao))
                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Cria o DataGridView dinamicamente
                        DataGridView dgv = new DataGridView
                        {
                            DataSource = dt,
                            Dock = DockStyle.Fill,
                            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                            BackgroundColor = Color.White,
                            BorderStyle = BorderStyle.None,
                            ReadOnly = true
                        };

                        // Estilo do cabeçalho
                        dgv.EnableHeadersVisualStyles = false;
                        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
                        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                        // Estilo das linhas
                        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                        // Limpa o panel e adiciona a grid
                        panel1.Controls.Clear();
                        panel1.Controls.Add(dgv);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Form2 f2 = new Form2())
            {
                // abre o Form2 como modal
                var resultado = f2.ShowDialog();

                // se o usuário fechou o form depois de salvar, recarrega os produtos
                if (resultado == DialogResult.OK || resultado == DialogResult.Cancel)
                {
                    CarregarProdutos();
                }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (panel1.Controls.Count > 0 && panel1.Controls[0] is DataGridView dgv)
            {
                if (dgv.SelectedRows.Count > 0)
                {
                    int idProduto = Convert.ToInt32(dgv.SelectedRows[0].Cells["id_produto"].Value);
                    string nomeProduto = dgv.SelectedRows[0].Cells["nome"].Value.ToString();

                    using (Form3 f3 = new Form3(idProduto, nomeProduto))
                    {
                        var resultado = f3.ShowDialog();
                        if (resultado == DialogResult.OK)
                        {
                            CarregarProdutos(); // atualiza a grid depois da alteração
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Selecione um produto na lista primeiro!",
                                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
