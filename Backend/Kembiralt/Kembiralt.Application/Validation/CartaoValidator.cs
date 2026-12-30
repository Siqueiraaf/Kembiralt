using Kembiralt.Application.DTOs;

namespace Kembiralt.Application.Validation;

public static class CartaoValidator
{
    public static bool EhValido(DadosCartaoRequest? cartao)
    {
        if (cartao is null)
            return false;

        var numero = SomenteDigitos(cartao.Numero);
        if (numero.Length is < 13 or > 19 || !LuhnValido(numero))
            return false;

        if (string.IsNullOrWhiteSpace(cartao.NomeTitular))
            return false;

        if (!ValidadeValida(cartao.Validade))
            return false;

        var cvv = SomenteDigitos(cartao.Cvv);
        return cvv.Length is 3 or 4;
    }

    public static string UltimosDigitos(DadosCartaoRequest cartao)
    {
        var numero = SomenteDigitos(cartao.Numero);
        return numero[^4..];
    }

    private static bool LuhnValido(string numero)
    {
        var soma = 0;
        var dobrar = false;

        for (var i = numero.Length - 1; i >= 0; i--)
        {
            var digito = numero[i] - '0';
            if (dobrar)
            {
                digito *= 2;
                if (digito > 9)
                    digito -= 9;
            }

            soma += digito;
            dobrar = !dobrar;
        }

        return soma % 10 == 0;
    }

    private static bool ValidadeValida(string validade)
    {
        var partes = validade.Split('/');
        if (partes.Length != 2)
            return false;

        if (!int.TryParse(partes[0], out var mes) || mes is < 1 or > 12)
            return false;

        if (!int.TryParse(partes[1], out var ano))
            return false;

        if (ano < 100)
            ano += 2000;

        var agora = DateTime.UtcNow;
        return ano > agora.Year || (ano == agora.Year && mes >= agora.Month);
    }

    private static string SomenteDigitos(string? valor) =>
        new((valor ?? string.Empty).Where(char.IsDigit).ToArray());
}
