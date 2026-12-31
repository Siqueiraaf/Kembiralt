using Kembiralt.Domain.Enums;

namespace Kembiralt.Application.DTOs;

public record CriarContratacaoRequest(
    int PacoteId,
    string Empresa,
    string NomeResponsavel,
    string Email,
    string Cnpj,
    string Telefone,
    FormaPagamento FormaPagamento = FormaPagamento.Pix,
    DadosCartaoRequest? Cartao = null,
    int Parcelas = 1);

public record DadosCartaoRequest(
    string Numero,
    string NomeTitular,
    string Validade,
    string Cvv,
    string Cep = "",
    string NumeroEndereco = "");

public record ContratacaoResponse(
    Guid Id,
    int PacoteId,
    string PacoteNome,
    int ValorCentavos,
    StatusContratacao Status,
    StatusPagamento StatusPagamento,
    string Gateway,
    bool PagamentoSimulado,
    FormaPagamento FormaPagamento,
    string? QrCode,
    string? PayUrl,
    string? UltimosDigitosCartao,
    string? LinhaDigitavel,
    DateTime? VencimentoUtc,
    int Parcelas,
    int ValorParcelaCentavos,
    DateTime CriadaEmUtc);

public enum ResultadoSimulacao { Aprovado, Recusado }

public record SimularPagamentoRequest(ResultadoSimulacao Resultado);
