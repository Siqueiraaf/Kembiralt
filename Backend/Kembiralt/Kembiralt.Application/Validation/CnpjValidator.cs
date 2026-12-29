namespace Kembiralt.Application.Validation;

public static class CnpjValidator
{
    public static string SomenteDigitos(string valor) =>
        new(valor.Where(char.IsDigit).ToArray());

    public static string Normalizar(string valor) =>
        new(valor.ToUpperInvariant()
            .Where(c => char.IsDigit(c) || c is >= 'A' and <= 'Z')
            .ToArray());

    public static bool EhValido(string cnpj)
    {
        var caracteres = Normalizar(cnpj);

        if (caracteres.Length != 14
            || caracteres.All(c => c == caracteres[0])
            || !char.IsDigit(caracteres[12])
            || !char.IsDigit(caracteres[13]))
            return false;

        return CalcularDigito(caracteres, 12) == caracteres[12] - '0'
            && CalcularDigito(caracteres, 13) == caracteres[13] - '0';
    }

    private static int CalcularDigito(string caracteres, int tamanho)
    {
        var soma = 0;
        var peso = tamanho - 7;
        for (var i = 0; i < tamanho; i++)
        {
            soma += (caracteres[i] - 48) * peso--;
            if (peso < 2) peso = 9;
        }
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
