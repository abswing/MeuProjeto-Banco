// Removido namespace para facilitar uso global
public abstract class Conta
{
    public Pessoa Titular { get; set; }
    public long Numero { get; set; }
    public int Agencia { get; set; }
    public double Saldo { get; protected set; }
    public double TaxaSaque { get; protected set; }

    public Conta(Pessoa titular, long numero, int agencia, double saldo = 0, double taxaSaque = 0)
    {
        Titular = titular;
        Numero = numero;
        Agencia = agencia;
        Saldo = saldo;
        TaxaSaque = taxaSaque;
    }

    public virtual void Sacar(double valor)
    {
        if (valor + TaxaSaque <= Saldo)
            Saldo -= (valor + TaxaSaque);
        else
            Console.WriteLine("Saldo insuficiente para saque.");
    }

    public abstract double ConsultarSaldo();

    public abstract void Depositar(double valor);

    public abstract void Transferir(Conta contaDestino, double valor);

}