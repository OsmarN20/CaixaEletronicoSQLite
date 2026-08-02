namespace CaixaEletronicoSQLite.Models
{
    public class Conta
    {
        public string Nome { get; private set; }

        public int NumeroConta { get; private set; }

        public decimal Saldo { get; private set; }

        private static Random numeroConta = new Random();

        private static readonly List<int> _NumerosGerados = [];

        public Conta(string nome)
        {
            Nome = nome;

            int numero;

            while (true)
            {
                numero = numeroConta.Next(100000, 1000000);

                if (!_NumerosGerados.Contains(numero))
                {
                    _NumerosGerados.Add(numero);
                    break;
                }
            }

            NumeroConta = numero;
            Saldo = 0;
        }


        //Construtor para o banco de dados
        public Conta(string nome, int numeroConta, decimal saldo)
        {
            Nome = nome;
            NumeroConta = numeroConta;
            Saldo = saldo;

            if (!_NumerosGerados.Contains(numeroConta))
            {
                _NumerosGerados.Add(numeroConta);
            }
        }

        
        public void AdicionarSaldo(decimal valor)
        {
            Saldo += valor;
        }

        public void RemoverSaldo(decimal valor)
        {
            Saldo -= valor;
        }

    }
}
