using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace Cinema_Assentos.Data
{
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["CinemaDb"];
                return setting == null ? "Server=localhost;Port=3306;Database=db_cinema_ifsp;Uid=root;Pwd=root;CharSet=utf8mb4;" : setting.ConnectionString;
            }
        }

        public static DataTable ExecutarConsulta(string sql, params MySqlParameter[] parametros)
        {
            try
            {
                using (var connection = new MySqlConnection(ConnectionString))
                using (var command = new MySqlCommand(sql, connection))
                using (var adapter = new MySqlDataAdapter(command))
                {
                    if (parametros != null) command.Parameters.AddRange(parametros);
                    var table = new DataTable(); adapter.Fill(table); return table;
                }
            }
            catch (Exception ex) { throw new InvalidOperationException(MensagemAmigavel(ex), ex); }
        }

        public static int ExecutarComando(string sql, params MySqlParameter[] parametros)
        {
            try
            {
                using (var connection = new MySqlConnection(ConnectionString))
                using (var command = new MySqlCommand(sql, connection))
                {
                    if (parametros != null) command.Parameters.AddRange(parametros);
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new InvalidOperationException(MensagemAmigavel(ex), ex); }
        }

        public static bool TestarConexao(out string mensagem)
        {
            try { using (var c = new MySqlConnection(ConnectionString)) { c.Open(); mensagem = "Conexão realizada com sucesso."; return true; } }
            catch (Exception ex) { mensagem = MensagemAmigavel(ex); return false; }
        }

        private static string MensagemAmigavel(Exception exception)
        {
            var mysql = exception as MySqlException;
            if (mysql == null) return "Não foi possível acessar o banco de dados: " + exception.Message;
            switch (mysql.Number)
            {
                case 1062: return "Registro duplicado. Verifique os campos UNIQUE ou a chave primária.";
                case 1451: return "Não é possível excluir: existem registros relacionados por chave estrangeira.";
                case 1452: return "Não é possível salvar: a chave estrangeira informada não existe.";
                case 3819: return "Os valores informados violam uma regra CHECK do banco de dados.";
                case 1045: return "Usuário ou senha do MySQL inválidos.";
                case 1049: return "O banco db_cinema_ifsp não existe. Execute o Docker Compose.";
                case 2003: return "MySQL não está disponível. Verifique se o container Docker está em execução.";
                default: return "Erro do MySQL (" + mysql.Number + "): " + mysql.Message;
            }
        }
        public static MySqlParameter Parametro(string nome, object valor) { return new MySqlParameter(nome, valor ?? DBNull.Value); }
    }
}
