using Kembiralt.Application.DTOs;
using Kembiralt.Application.Exceptions;
using Kembiralt.Application.Interfaces;
using Kembiralt.Application.Validation;
using Kembiralt.Domain.Entities;
using Kembiralt.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Net.Mail;

namespace Kembiralt.Application.Services;

public class ContratacaoService
{
    private readonly IPacoteRepository _pacotes;
    private readonly IContratacaoRepository _contratacoes;
    private readonly IGatewayPagamento _gateway;
    private readonly ILogger<ContratacaoService> _logger;

    public ContratacaoService(IPacoteRepository pacotes,
        IContratacaoRepository contratacoes, IGatewayPagamento gateway,
        ILogger<ContratacaoService> logger)
    {
        _pacotes = pacotes;
        _contratacoes = contratacoes;
        _gateway = gateway;
        _logger = logger;
    }

    public async Task<(ContratacaoResponse Resposta, bool Nova)> CriarAsync(
        CriarContratacaoRequest request, string? chaveIdempotencia,
        CancellationToken cancellationToken)
    {
        Validar(request, chaveIdempotencia);

        var existente = await _contratacoes.ObterPorChaveIdempotenciaAsync(
            chaveIdempotencia!, cancellationToken);
        if (existente is not null)
        {
            _logger.LogInformation(
                "Contratacao existente retornada por idempotencia {ContratacaoId}",
                existente.Id);
            return (Mapear(existente), false);
        }

        var pacote = await _pacotes.ObterAtivoPorIdAsync(request.PacoteId, cancellationToken)
            ?? throw new NaoEncontradoException("Pacote não encontrado ou inativo.");

        var contratacao = new Contratacao(
            pacote.Id,
            pacote.PrecoMensal,
            request.Empresa.Trim(),
            request.NomeResponsavel.Trim(),
            request.Email.Trim().ToLowerInvariant(),
            CnpjValidator.Normalizar(request.Cnpj),
            CnpjValidator.SomenteDigitos(request.Telefone),
            chaveIdempotencia!);

        var ultimosDigitos = request.Cartao is null
            ? null
            : CartaoValidator.UltimosDigitos(request.Cartao);

        // Sem juros: a primeira parcela absorve o resto da divisão em centavos.
        var valorParcelaCentavos =
            (contratacao.ValorCentavos + request.Parcelas - 1) / request.Parcelas;

        var pagamento = new Pagamento(
            contratacao.Id,
            _gateway.Nome,
            _gateway.Simulado,
            request.FormaPagamento,
            ultimosDigitos,
            request.Parcelas,
            valorParcelaCentavos);
        await _contratacoes.AdicionarAsync(contratacao, pagamento, cancellationToken);

        try
        {
            var resultado = await _gateway.CriarPagamentoAsync(
                contratacao, request.FormaPagamento, request.Cartao,
                request.Parcelas, cancellationToken);
            pagamento.RegistrarInicio(
                resultado.TransacaoId,
                resultado.QrCode,
                resultado.PayUrl,
                resultado.LinhaDigitavel,
                resultado.VencimentoUtc);

            // Cartão aprovado na hora pelo gateway (ex.: Asaas CONFIRMED).
            if (resultado.Aprovado)
            {
                pagamento.Aprovar();
                contratacao.MarcarComoPaga();
            }
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex,
                "Falha ao criar pagamento no gateway {Gateway} para contratacao {ContratacaoId}",
                _gateway.Nome, contratacao.Id);
            pagamento.Falhar();
            contratacao.MarcarComoFalha();
        }

        await _contratacoes.SalvarAsync(cancellationToken);

        _logger.LogInformation(
            "Contratacao criada {ContratacaoId} pacote {PacoteId} valor {ValorCentavos} gateway {Gateway} simulado {Simulado} forma {FormaPagamento} parcelas {Parcelas} status {Status}",
            contratacao.Id, contratacao.PacoteId, contratacao.ValorCentavos,
            _gateway.Nome, _gateway.Simulado, request.FormaPagamento, request.Parcelas, contratacao.Status);

        return (Mapear(contratacao, pacote.Nome, pagamento), true);
    }

    public async Task<ContratacaoResponse> ObterAsync(Guid id, CancellationToken cancellationToken)
    {
        var contratacao = await _contratacoes.ObterPorIdAsync(id, cancellationToken)
            ?? throw new NaoEncontradoException("Contratação não encontrada.");
        return Mapear(contratacao);
    }

    public async Task<ContratacaoResponse> CancelarAsync(Guid id, CancellationToken cancellationToken)
    {
        var contratacao = await ObterEntidadeAsync(id, cancellationToken);
        if (contratacao.Status == StatusContratacao.Cancelada)
            return Mapear(contratacao);

        try
        {
            contratacao.Pagamento?.Cancelar();
            contratacao.Cancelar();
        }
        catch (InvalidOperationException ex)
        {
            throw new ConflitoException(ex.Message);
        }

        await _contratacoes.SalvarAsync(cancellationToken);

        _logger.LogInformation("Contratacao cancelada {ContratacaoId}", id);

        return Mapear(contratacao);
    }

    public async Task<ContratacaoResponse> SimularPagamentoAsync(
        Guid id, ResultadoSimulacao resultado, CancellationToken cancellationToken)
    {
        var contratacao = await ObterEntidadeAsync(id, cancellationToken);
        var pagamento = contratacao.Pagamento
            ?? throw new ConflitoException("Contratação sem pagamento associado.");

        if (!pagamento.Simulado)
            throw new ConflitoException("Simulação disponível apenas no gateway mock.");

        try
        {
            if (resultado == ResultadoSimulacao.Aprovado)
            {
                pagamento.Aprovar();
                contratacao.MarcarComoPaga();
            }
            else
            {
                pagamento.Recusar();
                contratacao.MarcarComoFalha();
            }
        }
        catch (InvalidOperationException ex)
        {
            throw new ConflitoException(ex.Message);
        }

        await _contratacoes.SalvarAsync(cancellationToken);

        _logger.LogInformation(
            "Pagamento simulado {Resultado} para contratacao {ContratacaoId}",
            resultado, id);

        return Mapear(contratacao);
    }

    private async Task<Contratacao> ObterEntidadeAsync(Guid id, CancellationToken cancellationToken) =>
        await _contratacoes.ObterPorIdAsync(id, cancellationToken)
        ?? throw new NaoEncontradoException("Contratação não encontrada.");

    private static void Validar(CriarContratacaoRequest request, string? chaveIdempotencia)
    {
        if (string.IsNullOrWhiteSpace(chaveIdempotencia) || chaveIdempotencia.Length > 80)
            throw new ValidacaoException("Header Idempotency-Key é obrigatório (máx. 80 caracteres).");
        if (request.PacoteId <= 0)
            throw new ValidacaoException("Pacote inválido.");
        if (string.IsNullOrWhiteSpace(request.Empresa))
            throw new ValidacaoException("Empresa é obrigatória.");
        if (string.IsNullOrWhiteSpace(request.NomeResponsavel))
            throw new ValidacaoException("Nome do responsável é obrigatório.");
        if (!EmailValido(request.Email))
            throw new ValidacaoException("E-mail inválido.");
        if (!CnpjValidator.EhValido(request.Cnpj))
            throw new ValidacaoException("CNPJ inválido.");

        var telefone = CnpjValidator.SomenteDigitos(request.Telefone);
        if (telefone.Length is < 10 or > 11)
            throw new ValidacaoException("Telefone deve ter DDD + número (10 ou 11 dígitos).");

        if (!Enum.IsDefined(request.FormaPagamento))
            throw new ValidacaoException("Forma de pagamento inválida.");

        if (request.FormaPagamento is FormaPagamento.CartaoCredito or FormaPagamento.CartaoDebito
            && !CartaoValidator.EhValido(request.Cartao))
            throw new ValidacaoException("Dados do cartão inválidos.");

        if (request.Parcelas is < 1 or > 3)
            throw new ValidacaoException("Parcelamento permitido apenas de 1 a 3 vezes.");
        if (request.Parcelas > 1 && request.FormaPagamento != FormaPagamento.CartaoCredito)
            throw new ValidacaoException("Parcelamento disponível apenas no cartão de crédito.");

        // O gateway de cartão de crédito exige CEP e número do endereço do titular.
        if (request.FormaPagamento == FormaPagamento.CartaoCredito)
        {
            var cep = CnpjValidator.SomenteDigitos(request.Cartao?.Cep ?? string.Empty);
            if (cep.Length != 8 || string.IsNullOrWhiteSpace(request.Cartao?.NumeroEndereco))
                throw new ValidacaoException("Informe CEP e número do endereço do titular do cartão.");
        }
    }

    private static bool EmailValido(string email)
    {
        try { return new MailAddress(email).Address == email.Trim(); }
        catch { return false; }
    }

    private static ContratacaoResponse Mapear(Contratacao contratacao) =>
        Mapear(contratacao, contratacao.Pacote?.Nome ?? string.Empty, contratacao.Pagamento);

    private static ContratacaoResponse Mapear(Contratacao contratacao, string pacoteNome, Pagamento? pagamento) =>
        new(contratacao.Id, contratacao.PacoteId, pacoteNome, contratacao.ValorCentavos, contratacao.Status,
            pagamento?.Status ?? StatusPagamento.Falhou,
            pagamento?.Gateway ?? string.Empty,
            pagamento?.Simulado ?? false,
            pagamento?.Forma ?? FormaPagamento.Pix,
            pagamento?.QrCode, pagamento?.PayUrl,
            pagamento?.UltimosDigitosCartao,
            pagamento?.LinhaDigitavel,
            pagamento?.VencimentoUtc,
            pagamento?.Parcelas ?? 1,
            pagamento?.ValorParcelaCentavos ?? contratacao.ValorCentavos,
            contratacao.CriadaEmUtc);
}
