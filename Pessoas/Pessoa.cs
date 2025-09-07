using System;

public abstract class Pessoa
{
    public int NumeroDePessoas { get; set; }
    public int Id { get; set; }
    public string Endereco { get; set; }
    public string Telefone { get; set; }
    public string Email { get; set; }

    public Pessoa(int id, string endereco, string telefone, string email)
    {
        Id = id;
        Endereco = endereco;
        Telefone = telefone;
        Email = email;
        NumeroDePessoas++;
    }
    


}