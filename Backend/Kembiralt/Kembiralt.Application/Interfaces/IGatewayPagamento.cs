using Kembiralt.Application.DTOs;
using Kembiralt.Domain.Entities;
using Kembiralt.Domain.Enums;

namespace Kembiralt.Application.Interfaces;

public record GatewayPagamentoResultado(
    string? TransacaoId,
    string? QrCode,
    string? PayUrl,
    string? LinhaDigitavel = null,
    DateTime? VencimentoUtc = null,
    bool Aprovado = false);

public interface IGatewayPagamento
{
    string Nome { get; }
    bool Simulado { get; }

    Task<GatewayPagamentoResultado> CriarPagamentoAsync(
        Contratacao contratacao,
        FormaPagamento forma,
        DadosCartaoRequest? cartao,
        int parcelas,
        CancellationToken cancellationToken);
}
