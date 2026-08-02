using CaixaEletronicoSQLite.Aplicacao;
using CaixaEletronicoSQLite.Interfaces;
using CaixaEletronicoSQLite.Repositorios;

IContaRepositorio contaRepositorio = new ContaRepositorio();

var caixa = new CaixaContaAplicacao(contaRepositorio);

caixa.Iniciar();
