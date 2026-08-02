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

        public void Depositar(decimal valor)
        {
            Saldo += valor;
        }

        public bool Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                return false;
            }

            if (Saldo < valor)
            {
                return false;
            }

            Saldo -= valor;

            return true;
        }

        public bool Transferir(decimal valor)
        {
            if (valor <= 0)
            {
                return false;
            }
            if (Saldo < valor)
            {
                return false;
            }

            Saldo -= valor;

            return true;
        }

        public void ReceberTransferencia(decimal valor)
        {
            Saldo += valor;
        }

    }
}
