using Kembiralt.Domain.Entities;

namespace Kembiralt.Application.Interfaces;

public record GatewayPagamentoResultado(string? TransacaoId, string? QrCode, string? PayUrl);

public interface IGatewayPagamento
{
    string Nome { get; }
    bool Simulado { get; }
    Task<GatewayPagamentoResultado> CriarPixAsync(Contratacao contratacao, CancellationToken cancellationToken);
}
