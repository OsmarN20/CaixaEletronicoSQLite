using CaixaEletronicoSQLite.Apresentacao;
using CaixaEletronicoSQLite.Interfaces;
using System.Security.Principal;

namespace CaixaEletronicoSQLite.Aplicacao
{
    public class CaixaContaAplicacao
    {
        private readonly IContaRepositorio _contaRepositorio;

        public CaixaContaAplicacao(IContaRepositorio contaRepositorio)
        {
            _contaRepositorio = contaRepositorio;
        }

        public void Iniciar()
        {
            var executar = true;

            while (executar)
            {
                MenuConta.Menu();

                Console.Write("Digite uma das opções acima: ");

                var opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Clear();
                        _contaRepositorio.CriarConta();
                        break;

                    case "2":
                        Console.Clear();
                        _contaRepositorio.Depositar();
                        break;

                    case "3":
                        Console.Clear();
                        _contaRepositorio.Sacar();
                        break;

                    case "4":
                        Console.Clear();
                        _contaRepositorio.Transferir();
                        break;

                    case "5":
                        Console.Clear();
                        _contaRepositorio.ConsultarSaldo();
                        break;

                    case "6":
                        Console.Clear();
                        _contaRepositorio.ConsultarHistoricoTransacoes();
                        break;

                    case "7":
                        Console.Clear();
                        _contaRepositorio.DeletarConta();
                        break;

                    case "8":
                        Console.Clear();
                        _contaRepositorio.DeletarContas();
                        break;

                    case "9":
                        Console.Clear();
                        Console.WriteLine("Finalizando Programa...");
                        executar = false;
                        break;

                    default:
                        OpcaoIvalida();
                        break;
                }
            }

        }

        private void OpcaoIvalida()
        {
            Console.Clear();
            Console.WriteLine("Digite uma opção válida!\n");
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
