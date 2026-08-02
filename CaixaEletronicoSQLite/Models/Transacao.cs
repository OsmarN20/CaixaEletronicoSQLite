namespace CaixaEletronicoSQLite.Models
{
    public class Transacao
    {
        public void Depositar(Conta conta, decimal valor)
        {
            conta.AdicionarSaldo(valor);
        }

        public bool Sacar(Conta conta, decimal valor)
        {
            if (valor <= 0)
            {
                return false;
            }

            if (conta.Saldo < valor)
            {
                return false;
            }

            conta.RemoverSaldo(valor);

            return true;
        }

        public bool Transferir(Conta conta, decimal valor)
        {
            if (valor <= 0)
            {
                return false;
            }
            if (conta.Saldo < valor)
            {
                return false;
            }

            conta.RemoverSaldo(valor);

            return true;
        }

        public void ReceberTransferencia(Conta conta, decimal valor)
        {
            conta.AdicionarSaldo(valor);
        }
    }
}