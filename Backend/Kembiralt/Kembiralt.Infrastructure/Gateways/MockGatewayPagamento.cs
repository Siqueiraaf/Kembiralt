using Kembiralt.Application.DTOs;
using Kembiralt.Application.Interfaces;
using Kembiralt.Domain.Entities;
using Kembiralt.Domain.Enums;

namespace Kembiralt.Infrastructure.Gateways;

public class MockGatewayPagamento : IGatewayPagamento
{
    public string Nome => "mock";
    public bool Simulado => true;

    public async Task<GatewayPagamentoResultado> CriarPagamentoAsync(
        Contratacao contratacao,
        FormaPagamento forma,
        DadosCartaoRequest? cartao,
        int parcelas,
        CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken);

        return forma switch
        {
            FormaPagamento.Pix => new GatewayPagamentoResultado(
                TransacaoId: $"mock-{contratacao.Id}",
                QrCode: $"SIMULADO-PIX-{contratacao.Id}",
                PayUrl: null),

            FormaPagamento.Boleto => new GatewayPagamentoResultado(
                TransacaoId: $"mock-boleto-{contratacao.Id}",
                QrCode: null,
                PayUrl: null,
                LinhaDigitavel: $"SIMULADO-BOLETO-{contratacao.Id:N}",
                VencimentoUtc: DateTime.UtcNow.Date.AddDays(3)),

            FormaPagamento.CartaoCredito or FormaPagamento.CartaoDebito =>
                new GatewayPagamentoResultado(
                    TransacaoId: $"mock-cartao-{contratacao.Id}",
                    QrCode: null,
                    PayUrl: null),

            _ => throw new InvalidOperationException($"Forma de pagamento não suportada: {forma}."),
        };
    }
}
