using System;
using System.Collections.Generic;

public class PessoaFisica : Pessoa
{
    public string Nome { get; set; }
    public string Sobrenome { get; set; }
    public string RG { get; set; }
    public string CPF { get; set; }
    public DateTime DataNascimento { get; set; }
    public double RendaMensal { get; set; }
    public int Idade => Auxiliar.CalcularIdade(DataNascimento);
    public string FaixaEtaria => Auxiliar.FaixaEtaria(Idade);





    public PessoaFisica(int id, string endereco, string telefone, string email, string nome, string sobrenome, string rg, string cpf, DateTime dataNascimento, double rendaMensal = 0)
        : base(id, endereco, telefone, email)
    {
        Nome = nome;
        Sobrenome = sobrenome;
        RG = rg;
        CPF = cpf;
        DataNascimento = dataNascimento;
        RendaMensal = rendaMensal;
    }


}
