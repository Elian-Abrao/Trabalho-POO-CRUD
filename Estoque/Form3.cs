using System;
using System.Windows.Forms;
using Npgsql;

namespace Estoque
{
    public partial class Form3 : Form
    {
        private int idProduto;
        private string nomeProduto;

        public Form3(int idProduto, string nomeProduto)
        {
            InitializeComponent();
            this.idProduto = idProduto;
            this.nomeProduto = nomeProduto;
            this.Text = $"Editar Estoque - {nomeProduto}";
        }

        private void btnADC_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int qtdAdicionar) || qtdAdicionar <= 0)
            {
                MessageBox.Show("Digite um valor inteiro maior que 0!",
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conexao = Database.AbrirConexao())
                {
                    string sql = "UPDATE produto SET quantidade = quantidade + @qtd WHERE id_produto = @id";
                    using (var cmd = new NpgsqlCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("qtd", qtdAdicionar);
                        cmd.Parameters.AddWithValue("id", idProduto);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Quantidade adicionada com sucesso!",
                                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar produto: " + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRem_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int qtdRemover) || qtdRemover <= 0)
            {
                MessageBox.Show("Digite um valor inteiro maior que 0!",
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conexao = Database.AbrirConexao())
                {
                    // Primeiro pega a quantidade atual
                    string sqlSelect = "SELECT quantidade FROM produto WHERE id_produto = @id";
                    int quantidadeAtual = 0;

                    using (var cmdSelect = new NpgsqlCommand(sqlSelect, conexao))
                    {
                        cmdSelect.Parameters.AddWithValue("id", idProduto);
                        var result = cmdSelect.ExecuteScalar();
                        if (result != null)
                            quantidadeAtual = Convert.ToInt32(result);
                    }

                    if (quantidadeAtual - qtdRemover < 0)
                    {
                        MessageBox.Show("A quantidade não pode ficar menor que 0!",
                                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Faz o update
                    string sqlUpdate = "UPDATE produto SET quantidade = quantidade - @qtd WHERE id_produto = @id";
                    using (var cmdUpdate = new NpgsqlCommand(sqlUpdate, conexao))
                    {
                        cmdUpdate.Parameters.AddWithValue("qtd", qtdRemover);
                        cmdUpdate.Parameters.AddWithValue("id", idProduto);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Quantidade removida com sucesso!",
                                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar produto: " + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
