using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Kembiralt.Application.DTOs;
using Kembiralt.Application.Interfaces;
using Kembiralt.Domain.Entities;
using Kembiralt.Domain.Enums;

namespace Kembiralt.Infrastructure.Gateways;

public class PagsmileGatewayPagamento : IGatewayPagamento
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private readonly string _baseUrl;
    private readonly string _appId;
    private readonly string _securityKey;
    private readonly string? _notifyUrl;

    public PagsmileGatewayPagamento(string baseUrl, string appId, string securityKey, string? notifyUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _appId = appId;
        _securityKey = securityKey;
        _notifyUrl = notifyUrl;
    }

    public string Nome => "pagsmile";
    public bool Simulado => false;

    public async Task<GatewayPagamentoResultado> CriarPagamentoAsync(
        Contratacao contratacao,
        FormaPagamento forma,
        DadosCartaoRequest? cartao,
        CancellationToken cancellationToken)
    {
        if (forma != FormaPagamento.Pix)
            throw new InvalidOperationException(
                $"O gateway Pagsmile está configurado apenas para Pix; forma solicitada: {forma}.");

        var payload = new Dictionary<string, object?>
        {
            ["app_id"] = _appId,
            ["method"] = "PIX",
            ["out_trade_no"] = contratacao.Id.ToString("N"),
            ["timestamp"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["subject"] = $"Contratação Kembiralt {contratacao.Id}",
            ["order_amount"] = (contratacao.ValorCentavos / 100m).ToString("0.00", CultureInfo.InvariantCulture),
            ["order_currency"] = "BRL",
            ["buyer_id"] = contratacao.Cnpj,
            ["customer"] = new Dictionary<string, object?>
            {
                ["name"] = contratacao.Empresa,
                ["email"] = contratacao.Email,
                ["phone"] = contratacao.Telefone,
                ["identify"] = new Dictionary<string, object?>
                {
                    ["type"] = "CNPJ",
                    ["number"] = contratacao.Cnpj,
                },
            },
        };

        if (!string.IsNullOrWhiteSpace(_notifyUrl))
            payload["notify_url"] = _notifyUrl;

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/trade/pay");
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_appId}:{_securityKey}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
        request.Content = JsonContent.Create(payload);

        using var response = await _http.SendAsync(request, cancellationToken);
        var corpo = await response.Content.ReadAsStringAsync(cancellationToken);

        using var documento = JsonDocument.Parse(corpo);
        var raiz = documento.RootElement;

        var code = raiz.TryGetProperty("code", out var codeEl) ? codeEl.GetString() : null;
        if (!response.IsSuccessStatusCode || code != "10000")
        {
            var msg = raiz.TryGetProperty("msg", out var msgEl) ? msgEl.GetString() : corpo;
            throw new InvalidOperationException($"Pagsmile recusou a criação do Pix: {msg}");
        }

        return new GatewayPagamentoResultado(
            TransacaoId: LerTexto(raiz, "trade_no"),
            QrCode: LerTexto(raiz, "qr_code"),
            PayUrl: LerTexto(raiz, "pay_url"));
    }

    private static string? LerTexto(JsonElement raiz, string propriedade) =>
        raiz.TryGetProperty(propriedade, out var el) && el.ValueKind == JsonValueKind.String
            ? el.GetString()
            : null;
}
