using CaixaEletronicoSQLite.Interfaces;
using CaixaEletronicoSQLite.Models;

namespace CaixaEletronicoSQLite.Repositorios
{
    public class ContaRepositorio : IContaRepositorio
    {
        private readonly List<Conta> _Contas = [];

        private readonly CaixaDados _caixaDados = new CaixaDados();

        private readonly Transacao _Transacao = new Transacao();


        //Construtor para criar o banco de dados e carregar as contas existentes
        public ContaRepositorio()
        {
            _caixaDados.CriarBancoDeDados();

            _Contas.AddRange(_caixaDados.CarregarContas());
        }

        public void CriarConta()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("||           Cadastrar Conta           ||");
            Console.WriteLine("=========================================\n");

            var nomeConta = NomeConta();

            var conta = new Conta(nomeConta);

            _Contas.Add(conta);
            _caixaDados.SalvarConta(conta);

            GerarConta(conta);
            Continuar();

        }

        public void Depositar()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("||        Deposite uma quantia         ||");
            Console.WriteLine("=========================================\n");

            GerarDeposito();
            Continuar();

        }

        public void Sacar()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("||          Saque uma quantia          ||");
            Console.WriteLine("=========================================\n");

            GerarSaque();
            Continuar();

        }

        public void Transferir()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("||        Transferir uma quantia        ||");
            Console.WriteLine("==========================================\n");

            GerarTranferencia();
            Continuar();

        }

        public void ConsultarSaldo()
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("||          Consultar uma conta          ||");
            Console.WriteLine("===========================================\n");

            ConsultarSaldoConta();
            Continuar();
        }

        public void ConsultarHistoricoTransacoes()
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("||          Consultar o histórico de uma conta          ||");
            Console.WriteLine("==========================================================\n");

            ConsultaHistoricoSaldo();
            Continuar();
        }

        public void DeletarConta()
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("||           Deletar uma conta           ||");
            Console.WriteLine("===========================================\n");

            DeletarUmaConta();
            Continuar();
        }

        public void DeletarContas()
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("||           Deletar todas as contas existentes           ||");
            Console.WriteLine("============================================================\n");

            DeletarTodasAsContas();
            Continuar();
        }


        private static string NomeConta()
        {
            while (true)
            {
                Console.Write("Digite o nome da conta: ");
                var nome = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(nome))
                {
                    Console.Clear();
                    Console.WriteLine("O nome da conta é obrigatório!\n");
                    continue;
                }

                if (nome.StartsWith("ç") || nome.StartsWith("Ç"))
                {
                    Console.Clear();
                    Console.WriteLine("Digite um nome válido!\n");
                    continue;
                }

                if (nome.Any(c => !char.IsLetter(c) && c != ' '))
                {
                    Console.Clear();
                    Console.WriteLine("Digite um nome válido!\n");
                    continue;
                }

                return nome;
            }
        }

        private static void Continuar()
        {

            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();

        }

        private static void GerarConta(Conta conta)
        {
            Console.Clear();
            Console.WriteLine("=========================================================");
            Console.WriteLine("||            Conta cadastrada com sucesso!            ||");
            Console.WriteLine("=========================================================");
            Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
            Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
            Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
            Console.WriteLine("=========================================================\n");
        }

        private void GerarDeposito()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas para depósito!\n");
                    return;
                }

                Console.Write("Digite o número da conta para depósito: ");
                var numeroConta = !int.TryParse(Console.ReadLine(), out int numero);

                if (numeroConta || numero <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Número de conta inválido!\n");
                    return;
                }

                foreach (Conta conta in _Contas)
                {
                    if (conta.NumeroConta == numero)
                    {
                        Console.WriteLine("\n=========================================================");
                        Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                        Console.WriteLine("=========================================================");

                        while (true)
                        {
                            Console.Write("\nDigite o valor do depósito: ");
                            var valorDeposito = !decimal.TryParse(Console.ReadLine(), out decimal valor);

                            if (valorDeposito || valor < 0)
                            {
                                Console.Clear();
                                Console.WriteLine("Valor de depósito inválido!\n");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||\n");
                                continue;
                            }

                            if (valor == 0)
                            {
                                Console.Clear();
                                Console.WriteLine("Valor do depósito não pode ser zero!\n");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||\n");
                                return;
                            }

                            _Transacao.Depositar(conta, valor);

                            _caixaDados.AtualizarConta(conta);

                            _caixaDados.SalvarHistoricoTransacoes(conta.NumeroConta,
                                $"Depósito de: R${valor:f2} realizado em {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

                            Console.Clear();
                            Console.WriteLine("Depósito realizado com sucesso!\n");
                            Console.WriteLine("=========================================================");
                            Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                            Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                            Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                            Console.WriteLine("=========================================================\n");
                            return;
                        }
                    }

                }

                Console.Clear();
                Console.WriteLine("Número da conta não encontrado!\n");
                continue;
            }

        }

        private void GerarSaque()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas para Saque!\n");
                    return;
                }

                Console.Write("Digite o número da conta para saque: ");
                var numeroConta = !int.TryParse(Console.ReadLine(), out int numero);

                if (numeroConta || numero < 0)
                {
                    Console.Clear();
                    Console.WriteLine("Número da conta inválido!\n");
                    return;
                }

                foreach (Conta conta in _Contas)
                {
                    if (conta.NumeroConta == numero)
                    {
                        Console.WriteLine("\n=========================================================");
                        Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                        Console.WriteLine("=========================================================");

                        while (true)
                        {
                            Console.Write("\nDigite o valor do saque: ");
                            var valorSaque = !decimal.TryParse(Console.ReadLine(), out decimal valor);

                            if (valorSaque || valor < 0)
                            {
                                Console.Clear();
                                Console.WriteLine("Valor do saque inválido!\n");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||\n");
                                continue;
                            }

                            if (valor == 0)
                            {
                                Console.Clear();
                                Console.WriteLine("Valor do saque não pode ser zero!\n");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||\n");
                                continue;
                            }

                            if (!_Transacao.Sacar(conta, valor))
                            {
                                Console.Clear();
                                Console.WriteLine("Saldo insuficiente para saque!\n");
                                return;
                            }

                            _caixaDados.AtualizarConta(conta);

                            _caixaDados.SalvarHistoricoTransacoes(conta.NumeroConta,
                                $"Saque de: R${valor:f2} realizado em {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

                            Console.Clear();
                            Console.WriteLine("Saque realizado com sucesso!\n");
                            Console.WriteLine("=========================================================");
                            Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                            Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                            Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                            Console.WriteLine("=========================================================\n");
                            return;
                        }
                    }

                }
                Console.Clear();
                Console.WriteLine("Número da conta não encontrado!\n");
                continue;
            }

        }

        private void GerarTranferencia()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas para transferência!\n");
                    return;
                }

                if (_Contas.Count < 2)
                {
                    Console.WriteLine("É necessária no mínimo 2 contas para fazer uma transferência!\n");
                    return;
                }

                Console.Write("Digite o número da conta para fazer a transferência: ");
                var numeroConta = !int.TryParse(Console.ReadLine(), out int numero);

                if (numeroConta || numero <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Número de conta inválido!\n");
                    return;
                }

                Conta? contaTranferir = null;

                foreach (Conta conta in _Contas)
                {
                    if (conta.NumeroConta == numero)
                    {
                        Console.WriteLine("\n=========================================================");
                        Console.WriteLine("                      Conta Remetente                      ");
                        Console.WriteLine("=========================================================");
                        Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                        Console.WriteLine("=========================================================\n");

                        contaTranferir = conta;
                        break;
                    }
                }

                if (contaTranferir is null)
                {
                    Console.Clear();
                    Console.WriteLine("Número da conta não encontrado!\n");
                    continue;
                }

                while (true)
                {
                    Console.Write("Digite o número da conta para receber a transferência: ");
                    var numeroContaReceber = !int.TryParse(Console.ReadLine(), out int numero2);

                    if (numeroContaReceber || numero2 <= 0)
                    {
                        Console.Clear();
                        foreach (Conta conta in _Contas)
                        {
                            if (conta.NumeroConta == numero)
                            {
                                Console.WriteLine("\n=========================================================");
                                Console.WriteLine("                      Conta Remetente                      ");
                                Console.WriteLine("=========================================================");
                                Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                                Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                                Console.WriteLine("=========================================================\n");

                                contaTranferir = conta;
                                break;
                            }
                        }
                        Console.WriteLine("Número de conta inválido!\n");
                        continue;
                    }
                    Conta? contaReceber = null;

                    foreach (Conta conta in _Contas)
                    {
                        if (conta.NumeroConta == numero2)
                        {
                            Console.Clear();
                            Console.WriteLine("\n=========================================================");
                            Console.WriteLine("                     Conta Destinatária                     ");
                            Console.WriteLine("=========================================================");
                            Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                            Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                            Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                            Console.WriteLine("=========================================================\n");

                            contaReceber = conta;
                            break;
                        }

                    }

                    if (contaReceber == null)
                    {
                        Console.Clear();
                        foreach (Conta conta in _Contas)
                        {
                            if (conta.NumeroConta == numero)
                            {
                                Console.WriteLine("\n=========================================================");
                                Console.WriteLine("                      Conta Remetente                      ");
                                Console.WriteLine("=========================================================");
                                Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                                Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                                Console.WriteLine("=========================================================\n");

                                contaReceber = conta;
                                break;
                            }
                        }
                        Console.WriteLine("Número da conta não encontrado!\n");
                        continue;
                    }

                    if (contaReceber == contaTranferir)
                    {
                        Console.Clear();
                        foreach (Conta conta in _Contas)
                        {
                            if (conta.NumeroConta == numero)
                            {
                                Console.WriteLine("\n=========================================================");
                                Console.WriteLine("                      Conta Remetente                      ");
                                Console.WriteLine("=========================================================");
                                Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                                Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                                Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                                Console.WriteLine("=========================================================\n");

                                contaTranferir = conta;
                                break;
                            }
                        }
                        Console.WriteLine("Não é possível transferir para a mesma conta!\n");
                        continue;
                    }

                    while (true)
                    {
                        Console.Write("Digite o valor da transferência: ");
                        var valorTransferencia = !decimal.TryParse(Console.ReadLine(), out decimal numero3);

                        if (valorTransferencia || numero3 <= 0)
                        {
                            Console.Clear();

                            Console.WriteLine("\n=========================================================");
                            Console.WriteLine("                      Conta Remetente                      ");
                            Console.WriteLine("=========================================================");
                            Console.WriteLine($"|| Número da conta: {contaTranferir.NumeroConta}||");
                            Console.WriteLine($"|| Nome da conta: {contaTranferir.Nome}||");
                            Console.WriteLine($"|| Saldo da conta: R${contaTranferir.Saldo:f2}||");
                            Console.WriteLine("=========================================================\n");

                            Console.WriteLine("Valor da transferência inválido!\n");
                            continue;
                        }

                        if (!_Transacao.Transferir(contaTranferir, numero3))
                        {
                            Console.Clear();
                            Console.WriteLine("\n=========================================================");
                            Console.WriteLine("                      Conta Remetente                      ");
                            Console.WriteLine("=========================================================");
                            Console.WriteLine($"|| Número da conta: {contaTranferir.NumeroConta}||");
                            Console.WriteLine($"|| Nome da conta: {contaTranferir.Nome}||");
                            Console.WriteLine($"|| Saldo da conta: R${contaTranferir.Saldo:f2}||");
                            Console.WriteLine("=========================================================\n");

                            Console.WriteLine("Saldo insuficiente para transferência!\n");
                            return;
                        }

                        _Transacao.ReceberTransferencia(contaReceber, numero3);

                        _caixaDados.AtualizarConta(contaTranferir);
                        _caixaDados.AtualizarConta(contaReceber);


                        _caixaDados.SalvarHistoricoTransacoes(contaTranferir.NumeroConta,
                            $"Transferência de: R${numero3:F2} enviada para a conta [{contaReceber.NumeroConta}]\n" + $"Em {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

                        _caixaDados.SalvarHistoricoTransacoes(contaReceber.NumeroConta,
                            $"Transferência de: R${numero3:F2} recebida da conta [{contaTranferir.NumeroConta}]\n" + $"Em {DateTime.Now:dd/MM/yyyy HH:mm:ss}");


                        Console.Clear();
                        Console.WriteLine($"Transferência realizada com sucesso!\n");

                        Console.WriteLine("=========================================================");
                        Console.WriteLine("                      Conta Remetente                      ");
                        Console.WriteLine("=========================================================");
                        Console.WriteLine($"|| Número da conta: {contaTranferir.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {contaTranferir.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${contaTranferir.Saldo:f2}||");
                        Console.WriteLine("=========================================================\n");


                        Console.WriteLine("\n=========================================================");
                        Console.WriteLine("                     Conta Destinatária                     ");
                        Console.WriteLine("=========================================================");
                        Console.WriteLine($"|| Número da conta: {contaReceber.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {contaReceber.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${contaReceber.Saldo:f2}||");
                        Console.WriteLine("=========================================================\n");

                        return;
                    }
                }
            }
        }

        private void ConsultarSaldoConta()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas!\n");
                    return;
                }


                Console.Write("Digite o número da conta: ");
                var numeroConta = !int.TryParse(Console.ReadLine(), out int numero);

                if (numeroConta || numero <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Número de conta inválido!\n");
                    return;
                }

                foreach (var conta in _Contas)
                {
                    if (conta.NumeroConta == numero)
                    {
                        Console.WriteLine("\n=========================================================");
                        Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                        Console.WriteLine("=========================================================\n");
                        return;
                    }
                }

                Console.Clear();
                Console.WriteLine("Conta não encontrado!\n");
                continue;
            }
        }

        private void ConsultaHistoricoSaldo()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas!\n");
                    return;
                }

                Console.Write("Digite o número da conta: ");
                var numeroConta = !int.TryParse(Console.ReadLine(), out int numero);

                if (numeroConta || numero <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Número de conta inválido!\n");
                    return;
                }

                foreach (var conta in _Contas)
                {
                    if (conta.NumeroConta == numero)
                    {
                        Console.WriteLine("\n=========================================================");
                        Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                        Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                        Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                        Console.WriteLine("=========================================================\n");

                        List<string> historico = _caixaDados.CarregarHistorico(conta.NumeroConta);

                        if (historico.Count == 0)
                        {
                            Console.WriteLine("Não há histórico de transações!\n");
                        }
                        else
                        {
                            foreach (var transacao in historico)
                            {
                                Console.WriteLine($"{transacao}\n");
                            }

                        }

                        return;
                    }
                }

                Console.Clear();
                Console.WriteLine("Conta não encontrada!\n");
                continue;
            }
        }

        private void DeletarUmaConta()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas!\n");
                    return;
                }

                Console.Write("Digite o número da conta: ");
                var numeroConta = !int.TryParse(Console.ReadLine(), out int numero);

                if (numeroConta || numero <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Número de conta inválido!\n");
                    return;
                }

                Conta? conta = null;

                foreach (var c in _Contas)
                {
                    if (c.NumeroConta == numero)
                    {
                        conta = c;
                        break;
                    }
                }

                if (conta is null)
                {
                    Console.Clear();
                    Console.WriteLine("Conta não encontrada!\n");
                    continue;
                }

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("\n=========================================================");
                    Console.WriteLine($"|| Número da conta: {conta.NumeroConta}||");
                    Console.WriteLine($"|| Nome da conta: {conta.Nome}||");
                    Console.WriteLine($"|| Saldo da conta: R${conta.Saldo:f2}||");
                    Console.WriteLine("=========================================================\n");

                    Console.Write("Deseja realmente deletar esta conta? (S/N): ");
                    var resposta = Console.ReadLine()?.Trim().ToUpper();

                    if (resposta == "S")
                    {
                        _Contas.Remove(conta);
                        _caixaDados.DeletarConta(conta.NumeroConta);
                        Console.Clear();
                        Console.WriteLine("Conta deletada com sucesso!\n");
                        return;
                    }

                    if (resposta == "N")
                    {
                        Console.Clear();
                        Console.WriteLine("Operação cancelada!\n");
                        return;
                    }

                    Console.Clear();
                    Console.WriteLine("Opção inválida!\n");
                    Continuar();
                    continue;
                }
            }
        }

        private void DeletarTodasAsContas()
        {
            while (true)
            {
                if (_Contas.Count == 0)
                {
                    Console.WriteLine("Não há contas cadastradas!\n");
                    return;
                }

                Console.Write("Digite a senha para continuar: ");
                var senha = Console.ReadLine()?.Trim();

                if (senha != "admin123456")
                {
                    Console.Clear();
                    Console.WriteLine("Senha incorreta!\n");
                    return;
                }

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=========================================================");
                    Console.WriteLine("                    Contas Cadastradas                    ");
                    Console.WriteLine("=========================================================\n");

                    foreach (Conta conta in _Contas)
                    {
                        Console.WriteLine("=========================================================");
                        Console.WriteLine($"Número da conta: {conta.NumeroConta}");
                        Console.WriteLine($"Nome da conta: {conta.Nome}");
                        Console.WriteLine($"Saldo da conta: R${conta.Saldo:f2}");
                        Console.WriteLine("=========================================================\n");
                    }

                    Console.Write("Deseja realmente deletar todas as contas? (S/N): ");
                    var resposta = Console.ReadLine()?.Trim().ToUpper();

                    if (resposta == "S")
                    {
                        _Contas.Clear();
                        _caixaDados.DeletarTodasAsContas();
                        Console.Clear();
                        Console.WriteLine("Todas as contas foram deletadas com sucesso!\n");
                        return;
                    }

                    if (resposta == "N")
                    {
                        Console.Clear();
                        Console.WriteLine("Operação cancelada!\n");
                        return;
                    }

                    Console.Clear();
                    Console.WriteLine("Operação inválida!\n");
                    Continuar();
                    continue;
                }
            }
        }
    }

}




