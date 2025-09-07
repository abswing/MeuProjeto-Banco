public class PessoaJuridica : Pessoa
{
    public List<PessoaFisica> Socios { get; set; } = new List<PessoaFisica>();
    public string CNPJ { get; set; }
    public string RazaoSocial { get; set; }
    public string NomeFantasia { get; set; }
    public string InscricaoEstadual { get; set; }
    public DateTime DataAbertura { get; set; }
    public double Faturamento { get; set; }

    public int Idade => Auxiliar.CalcularIdade(DataAbertura);

    public PessoaJuridica(
        int id,
        string endereco,
        string telefone,
        string email,
        string cnpj,
        string razaoSocial,
        string nomeFantasia,
        string inscricaoEstadual,
        DateTime dataAbertura,
        double faturamento)
        : base(id, endereco, telefone, email)
    {
        CNPJ = cnpj;
        RazaoSocial = razaoSocial;
        NomeFantasia = nomeFantasia;
        InscricaoEstadual = inscricaoEstadual;
        DataAbertura = dataAbertura;
        Faturamento = faturamento;
    }
}
