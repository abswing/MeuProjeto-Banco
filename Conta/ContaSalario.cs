// using Pessoa; // Removido pois Pessoa é um tipo, não um namespace
using System;

public class ContaSalario : Conta
{
	public ContaSalario(Pessoa titular, long numero, int agencia)
		: base(titular, numero, agencia, 0, 0)
	{
	}

	public override void Sacar(double valor)
	{
		if (valor <= Saldo)
			Saldo -= valor;
		else
			Console.WriteLine("Saldo insuficiente.");
	}

	public override double ConsultarSaldo() => Saldo;

	public override void Depositar(double valor)
	{
		Saldo += valor;
	}

	public override void Transferir(Conta contaDestino, double valor)
	{
		if (Titular == contaDestino.Titular && valor <= Saldo)
		{
			Saldo -= valor;
			contaDestino.Depositar(valor);
		}
		else
		{
			Console.WriteLine("Transferência não permitida.");
		}
	}
}
