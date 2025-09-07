
using System;

class Program
{
	static void Main(string[] args)
	{
		// Criando uma pessoa física
		var pf = new PessoaFisica(
			id: 1,
			endereco: "Rua A, 123",
			telefone: "11999999999",
			email: "bernardo@email.com",
			nome: "Bernardo",
			sobrenome: "Silva",
			rg: "1234567",
			cpf: "123.456.789-00",
			dataNascimento: new DateTime(1990, 1, 1),
			rendaMensal: 5000
		);

		// Criando uma conta corrente para a pessoa física
		var contaCorrente = new ContaCorrente(pf, 1001, 1, "SIMPLES");
		contaCorrente.Depositar(2000);
		contaCorrente.Sacar(500);
		Console.WriteLine($"Saldo Conta Corrente: {contaCorrente.ConsultarSaldo():C}");

		// Criando uma pessoa jurídica
		var pj = new PessoaJuridica(
			id: 2,
			endereco: "Av. Central, 456",
			telefone: "1133333333",
			email: "empresa@email.com",
			cnpj: "12.345.678/0001-99",
			razaoSocial: "Empresa Ltda",
			nomeFantasia: "Empresa Fantasia",
			inscricaoEstadual: "123456789",
			dataAbertura: new DateTime(2010, 5, 10),
			faturamento: 100000
		);

		// Criando uma conta salário para a pessoa física
		var contaSalario = new ContaSalario(pf, 2002, 1);
		contaSalario.Depositar(3000);
		Console.WriteLine($"Saldo Conta Salário: {contaSalario.ConsultarSaldo():C}");

		// Transferência entre contas do mesmo titular
		contaSalario.Transferir(contaCorrente, 1000);
		Console.WriteLine($"Saldo Conta Corrente após transferência: {contaCorrente.ConsultarSaldo():C}");
		Console.WriteLine($"Saldo Conta Salário após transferência: {contaSalario.ConsultarSaldo():C}");
	}
}
