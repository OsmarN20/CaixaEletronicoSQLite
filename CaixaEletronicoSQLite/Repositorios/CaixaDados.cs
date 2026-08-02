namespace CaixaEletronicoSQLite.Repositorios
{
    using CaixaEletronicoSQLite.Models;
    using Microsoft.Data.Sqlite;
    public class CaixaDados
    {
        private const string Conectar = "Data Source=caixa.db";

        public void CriarBancoDeDados()
        {
            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
            """
            CREATE TABLE IF NOT EXISTS Contas
            (
                NumeroConta INTEGER PRIMARY KEY,
                Nome TEXT NOT NULL,
                Saldo REAL NOT NULL
            );

            CREATE TABLE IF NOT EXISTS HistoricoTransacoes 
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                NumeroConta INTEGER NOT NULL,
                Transacao TEXT NOT NULL,

                FOREIGN KEY (NumeroConta) REFERENCES Contas(NumeroConta)
            );
            """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.ExecuteNonQuery();
        }

        public List<Conta> CarregarContas()
        {
            List<Conta> contas = [];

            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql = """SELECT NumeroConta, Nome, Saldo FROM Contas""";

            using var comando = new SqliteCommand(sql, conexao);

            using var ler = comando.ExecuteReader();

            while (ler.Read())
            {
                int numeroConta = ler.GetInt32(0);
                string nome = ler.GetString(1);
                decimal saldo = ler.GetDecimal(2);

                Conta conta = new Conta(nome, numeroConta, saldo);

                contas.Add(conta);
            }

            return contas;
        }

        public void SalvarConta(Conta conta)
        {
            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
                """
                INSERT INTO Contas (NumeroConta, Nome, Saldo)
                VALUES (@NumeroConta, @Nome, @Saldo)
                """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@NumeroConta", conta.NumeroConta);
            comando.Parameters.AddWithValue("@Nome", conta.Nome);
            comando.Parameters.AddWithValue("@Saldo", conta.Saldo);

            comando.ExecuteNonQuery();
        }

        public void AtualizarConta(Conta conta)
        {
            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
                """
                UPDATE Contas
                SET 
                    Nome = @Nome, 
                    Saldo = @Saldo
                WHERE NumeroConta = @NumeroConta
                """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@NumeroConta", conta.NumeroConta);
            comando.Parameters.AddWithValue("@Nome", conta.Nome);
            comando.Parameters.AddWithValue("@Saldo", conta.Saldo);

            comando.ExecuteNonQuery();
        }

        public void SalvarHistoricoTransacoes(int numeroConta, string transacao)
        {
            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
                """
                   INSERT INTO HistoricoTransacoes (NumeroConta, Transacao)
                   VALUES (@NumeroConta, @Transacao)
                """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@NumeroConta", numeroConta);
            comando.Parameters.AddWithValue("@Transacao", transacao);

            comando.ExecuteNonQuery();
        }

        //Adicionar método para carregar o histórico de transações de uma conta específica
        public List<string> CarregarHistorico(int numeroConta)
        {
            List<string> historico = [];

            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
                """
                    SELECT Transacao
                    FROM HistoricoTransacoes
                    WHERE NumeroConta = @NumeroConta
                    ORDER BY Id;
                """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@NumeroConta", numeroConta);

            using var ler = comando.ExecuteReader();

            while (ler.Read())
            {
                historico.Add(ler.GetString(0));
            }

            return historico;
        }

        public void DeletarConta(int numeroConta)
        {
            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
                """
                DELETE FROM HistoricoTransacoes
                WHERE NumeroConta = @NumeroConta;

                DELETE FROM Contas
                WHERE NumeroConta = @NumeroConta
                """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.Parameters.AddWithValue("@NumeroConta", numeroConta);

            comando.ExecuteNonQuery();
        }

        public void DeletarTodasAsContas()
        {
            using var conexao = new SqliteConnection(Conectar);

            conexao.Open();

            string sql =
                """
                DELETE FROM HistoricoTransacoes;

                DELETE FROM Contas
                """;

            using var comando = new SqliteCommand(sql, conexao);

            comando.ExecuteNonQuery();
        }

    }
}
