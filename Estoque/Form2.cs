using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace Estoque
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txtNome.Text.Trim();
                if (string.IsNullOrEmpty(nome))
                {
                    MessageBox.Show("O campo Nome não pode estar vazio!",
                                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtPreco.Text, out decimal preco))
                {
                    MessageBox.Show("Preço inválido! Digite um valor numérico.",
                                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(txtQuantidade.Text, out int quantidade))
                {
                    MessageBox.Show("Quantidade inválida! Digite um número inteiro.",
                                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var conexao = Database.AbrirConexao())
                {
                    string sql = "INSERT INTO produto (nome, preco, quantidade) VALUES (@nome, @preco, @quantidade)";
                    using (var cmd = new NpgsqlCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("nome", nome);
                        cmd.Parameters.AddWithValue("preco", preco);
                        cmd.Parameters.AddWithValue("quantidade", quantidade);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produto adicionado com sucesso!",
                                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close(); // fecha o popup
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar produto: " + ex.Message,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
