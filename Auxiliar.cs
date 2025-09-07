using System;

public static class Auxiliar
{
    public static int CalcularIdade(DateTime data)
    {
        var hoje = DateTime.Today;
        int idade = hoje.Year - data.Year;
        if (data.Date > hoje.AddYears(-idade)) idade--;
        return idade;
    }

    public static string FaixaEtaria(int idade)
    {
        if (idade <= 11) return "Criança";
        else if (idade <= 21) return "Jovem";
        else if (idade <= 59) return "Adulto";
        else return "Idoso";
    }
}
