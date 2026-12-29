using Kembiralt.Domain.Enums;

namespace Kembiralt.Application.DTOs;

public record CriarContratacaoRequest(
    int PacoteId,
    string Empresa,
    string NomeResponsavel,
    string Email,
    string Cnpj,
    string Telefone);

public record ContratacaoResponse(
    Guid Id,
    int PacoteId,
    string PacoteNome,
    int ValorCentavos,
    StatusContratacao Status,
    StatusPagamento StatusPagamento,
    string Gateway,
    bool PagamentoSimulado,
    string? QrCode,
    string? PayUrl,
    DateTime CriadaEmUtc);

public enum ResultadoSimulacao { Aprovado, Recusado }

public record SimularPagamentoRequest(ResultadoSimulacao Resultado);