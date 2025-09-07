public class ContaPoupanca : Conta
{

    public ContaPoupanca(Pessoa titular, long numero, int agencia)
        : base(titular, numero, agencia, 0)
    {
    }

    public override double ConsultarSaldo()
    {
        return Saldo;
    }

    public override void Depositar(double valor)
    {
        Saldo += valor;
    }

    public override void Transferir(Conta contaDestino, double valor)
    {
        if (Saldo >= valor)
        {
            Sacar(valor);
            contaDestino.Depositar(valor);
        }
        else
        {
            Console.WriteLine("Saldo insuficiente para transferência.");
        }
    }
}
