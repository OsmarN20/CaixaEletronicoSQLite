namespace CaixaEletronicoSQLite.Interfaces
{
    public interface IContaRepositorio
    {
        void CriarConta();
        void Depositar();
        void Sacar();
        void Transferir();
        void ConsultarSaldo();
        void ConsultarHistoricoTransacoes();
        void DeletarConta();
        void DeletarContas();

    }
}
