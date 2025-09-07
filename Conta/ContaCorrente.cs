
using System;


public class ContaCorrente : Conta
{
    public string Tipo { get; private set; }
    public double Limite { get; private set; }
    public double TaxaDoLimite { get; private set; }

    public ContaCorrente(Pessoa titular, long numero, int agencia, String tipo)
        : base(titular, numero, agencia, 0)
    {
        Tipo = tipo.ToUpper();

        double renda = 0;
        if (titular is PessoaFisica pf)
            renda = pf.RendaMensal;
        else if (titular is PessoaJuridica pj)
            renda = pj.Faturamento;


        if (tipo == "ESPECIAL" && renda <= 5000)
            throw new ArgumentException("Renda insuficiente para conta especial");


        if (tipo == "SIMPLES")
        {
            Limite = renda * 1.5;
            TaxaDoLimite = 0.05;
        }


        else if (tipo == "ESPECIAL")
        {
            Limite = renda * 2.5;
            TaxaDoLimite = 0.02;
        }

    }

    public override void Sacar(double valor)
    {
        if (Saldo - valor >= -Limite)
            Saldo -= valor;
        else
            Console.WriteLine("Saldo insuficiente para saque.");
    }

    public override void Depositar(double valor)
    {
        Saldo += valor;
    }

    public void Pagar(string codigoBarras)
    {
        Console.WriteLine($"Pagando boleto {codigoBarras}");
    }

    public override void Transferir(Conta contaDestino, double valor)
    {
        if (Saldo - valor >= -Limite)
        {
            Saldo -= valor;
            contaDestino.Depositar(valor);
            Console.WriteLine($"Transferência de {valor:C} realizada com sucesso.");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente para transferência.");
        }
    }

    public override double ConsultarSaldo()
    {
        return Saldo;
    }

    public void Emprestimo(double valor)
    {
        if (Saldo + valor <= Limite)
        {
            Saldo += valor;
            Console.WriteLine($"Empréstimo de {valor:C} concedido com sucesso.");
        }
        else
            Console.WriteLine("Limite de empréstimo excedido.");
    }


}
