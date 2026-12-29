using Kembiralt.Application.Interfaces;
using Kembiralt.Domain.Entities;

namespace Kembiralt.Infrastructure.Gateways;

public class MockGatewayPagamento : IGatewayPagamento
{
    public string Nome => "mock";
    public bool Simulado => true;

    public async Task<GatewayPagamentoResultado> CriarPixAsync(
        Contratacao contratacao, CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken);

        return new GatewayPagamentoResultado(
            TransacaoId: $"mock-{contratacao.Id}",
            QrCode: $"SIMULADO-PIX-{contratacao.Id}",
            PayUrl: null);
    }
}