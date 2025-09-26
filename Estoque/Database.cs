using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Estoque
{
    internal class Database
    {
        private static readonly string connString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Estoque;";
        public static NpgsqlConnection AbrirConexao()
        {
            var conexao = new NpgsqlConnection(connString);
            conexao.Open();
            return conexao;
        }
        public static class Queries
        {

        }
    }
}


