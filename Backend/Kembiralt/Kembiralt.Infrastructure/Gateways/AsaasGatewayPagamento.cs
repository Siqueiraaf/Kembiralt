using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Kembiralt.Application.DTOs;
using Kembiralt.Application.Interfaces;
using Kembiralt.Domain.Entities;
using Kembiralt.Domain.Enums;

namespace Kembiralt.Infrastructure.Gateways;

/// <summary>
/// Adapter do Asaas (sandbox ou produção, conforme a base URL e a chave).
/// Pix, boleto e cartão de crédito parcelado são criados pela API;
/// cartão de débito não é aceito diretamente pela API do Asaas e é recusado
/// com erro claro (no mock ele continua funcionando para demonstração).
/// </summary>
public class AsaasGatewayPagamento : IGatewayPagamento
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(60) };
    private readonly string _baseUrl;
    private readonly string _apiKey;

    public AsaasGatewayPagamento(string baseUrl, string apiKey)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _apiKey = apiKey;
    }

    public string Nome => "asaas";
    public bool Simulado => false;

    public async Task<GatewayPagamentoResultado> CriarPagamentoAsync(
        Contratacao contratacao,
        FormaPagamento forma,
        DadosCartaoRequest? cartao,
        int parcelas,
        CancellationToken cancellationToken)
    {
        if (forma == FormaPagamento.CartaoDebito)
            throw new InvalidOperationException(
                "O Asaas não aceita cartão de débito diretamente pela API; " +
                "use Pix, crédito ou boleto neste gateway.");

        var clienteId = await CriarClienteAsync(contratacao, cancellationToken);
        var cobranca = await CriarCobrancaAsync(
            contratacao, forma, cartao, parcelas, clienteId, cancellationToken);

        var cobrancaId = LerTexto(cobranca, "id")
            ?? throw new InvalidOperationException("Asaas não retornou o id da cobrança.");
        var status = LerTexto(cobranca, "status");
        var invoiceUrl = LerTexto(cobranca, "invoiceUrl");
        var vencimento = LerData(cobranca, "dueDate");

        string? qrCode = null;
        string? linhaDigitavel = null;

        if (forma == FormaPagamento.Pix)
        {
            var pix = await GetAsync($"/payments/{cobrancaId}/pixQrCode", cancellationToken);
            qrCode = LerTexto(pix, "payload");
            vencimento = LerData(pix, "expirationDate") ?? vencimento;
        }
        else if (forma == FormaPagamento.Boleto)
        {
            var boleto = await GetAsync(
                $"/payments/{cobrancaId}/identificationField", cancellationToken);
            linhaDigitavel = LerTexto(boleto, "identificationField");
        }

        var aprovado = status is "CONFIRMED" or "RECEIVED" or "RECEIVED_IN_CASH";

        return new GatewayPagamentoResultado(
            TransacaoId: cobrancaId,
            QrCode: qrCode,
            PayUrl: forma == FormaPagamento.Boleto
                ? LerTexto(cobranca, "bankSlipUrl") ?? invoiceUrl
                : invoiceUrl,
            LinhaDigitavel: linhaDigitavel,
            VencimentoUtc: vencimento,
            Aprovado: aprovado);
    }

    private async Task<string> CriarClienteAsync(
        Contratacao contratacao, CancellationToken cancellationToken)
    {
        var payload = new Dictionary<string, object?>
        {
            ["name"] = contratacao.Empresa,
            ["email"] = contratacao.Email,
            ["cpfCnpj"] = SomenteAlfanumerico(contratacao.Cnpj),
            ["phone"] = SomenteDigitos(contratacao.Telefone),
            ["externalReference"] = contratacao.Id.ToString(),
        };

        var cliente = await PostAsync("/customers", payload, cancellationToken);
        return LerTexto(cliente, "id")
            ?? throw new InvalidOperationException("Asaas não retornou o id do cliente.");
    }

    private async Task<JsonElement> CriarCobrancaAsync(
        Contratacao contratacao,
        FormaPagamento forma,
        DadosCartaoRequest? cartao,
        int parcelas,
        string clienteId,
        CancellationToken cancellationToken)
    {
        var valor = contratacao.ValorCentavos / 100m;
        var vencimento = forma == FormaPagamento.Boleto
            ? DateTime.UtcNow.Date.AddDays(3)
            : DateTime.UtcNow.Date;

        var payload = new Dictionary<string, object?>
        {
            ["customer"] = clienteId,
            ["billingType"] = forma switch
            {
                FormaPagamento.Pix => "PIX",
                FormaPagamento.Boleto => "BOLETO",
                FormaPagamento.CartaoCredito => "CREDIT_CARD",
                _ => throw new InvalidOperationException($"Forma não suportada: {forma}."),
            },
            ["dueDate"] = vencimento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["description"] = $"Contratação Kembiralt {contratacao.Id}",
            ["externalReference"] = contratacao.Id.ToString(),
        };

        if (forma == FormaPagamento.CartaoCredito && parcelas > 1)
        {
            payload["installmentCount"] = parcelas;
            payload["totalValue"] = valor;
        }
        else
        {
            payload["value"] = valor;
        }

        if (forma == FormaPagamento.CartaoCredito)
        {
            if (cartao is null)
                throw new InvalidOperationException("Dados do cartão são obrigatórios.");

            var (mes, ano) = SepararValidade(cartao.Validade);
            payload["creditCard"] = new Dictionary<string, object?>
            {
                ["holderName"] = cartao.NomeTitular,
                ["number"] = SomenteDigitos(cartao.Numero),
                ["expiryMonth"] = mes,
                ["expiryYear"] = ano,
                ["ccv"] = SomenteDigitos(cartao.Cvv),
            };
            payload["creditCardHolderInfo"] = new Dictionary<string, object?>
            {
                ["name"] = contratacao.NomeResponsavel,
                ["email"] = contratacao.Email,
                ["cpfCnpj"] = SomenteAlfanumerico(contratacao.Cnpj),
                ["postalCode"] = SomenteDigitos(cartao.Cep),
                ["addressNumber"] = cartao.NumeroEndereco,
                ["phone"] = SomenteDigitos(contratacao.Telefone),
            };
        }

        return await PostAsync("/payments", payload, cancellationToken);
    }

    private async Task<JsonElement> PostAsync(
        string caminho, object payload, CancellationToken cancellationToken)
    {
        using var request = CriarRequest(HttpMethod.Post, caminho);
        request.Content = JsonContent.Create(payload);
        return await EnviarAsync(request, cancellationToken);
    }

    private async Task<JsonElement> GetAsync(
        string caminho, CancellationToken cancellationToken)
    {
        using var request = CriarRequest(HttpMethod.Get, caminho);
        return await EnviarAsync(request, cancellationToken);
    }

    private HttpRequestMessage CriarRequest(HttpMethod metodo, string caminho)
    {
        var request = new HttpRequestMessage(metodo, $"{_baseUrl}{caminho}");
        request.Headers.Add("access_token", _apiKey);
        request.Headers.Add("User-Agent", "Kembiralt");
        request.Headers.Add("Accept", "application/json");
        return request;
    }

    private async Task<JsonElement> EnviarAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var response = await _http.SendAsync(request, cancellationToken);
        var corpo = await response.Content.ReadAsStringAsync(cancellationToken);

        JsonElement raiz;
        try
        {
            using var documento = JsonDocument.Parse(corpo);
            raiz = documento.RootElement.Clone();
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                $"Asaas retornou resposta inválida (HTTP {(int)response.StatusCode}).");
        }

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Asaas recusou a requisição: {LerErro(raiz) ?? $"HTTP {(int)response.StatusCode}"}");

        return raiz;
    }

    private static string? LerErro(JsonElement raiz)
    {
        if (raiz.TryGetProperty("errors", out var erros)
            && erros.ValueKind == JsonValueKind.Array
            && erros.GetArrayLength() > 0)
        {
            var primeiro = erros[0];
            if (primeiro.TryGetProperty("description", out var descricao))
                return descricao.GetString();
        }

        return null;
    }

    private static string? LerTexto(JsonElement raiz, string propriedade) =>
        raiz.TryGetProperty(propriedade, out var el) && el.ValueKind == JsonValueKind.String
            ? el.GetString()
            : null;

    private static DateTime? LerData(JsonElement raiz, string propriedade)
    {
        var texto = LerTexto(raiz, propriedade);
        return DateTime.TryParse(
            texto, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var data)
            ? data
            : null;
    }

    private static (string Mes, string Ano) SepararValidade(string validade)
    {
        var partes = validade.Split('/');
        if (partes.Length != 2)
            throw new InvalidOperationException("Validade do cartão inválida.");

        var ano = partes[1].Trim();
        if (ano.Length == 2)
            ano = $"20{ano}";

        return (partes[0].Trim().PadLeft(2, '0'), ano);
    }

    private static string SomenteDigitos(string valor) =>
        new(valor.Where(char.IsDigit).ToArray());

    private static string SomenteAlfanumerico(string valor) =>
        new(valor.Where(char.IsLetterOrDigit).ToArray());
}
