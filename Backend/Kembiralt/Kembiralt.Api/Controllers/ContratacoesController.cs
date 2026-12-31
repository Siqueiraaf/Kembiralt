using Kembiralt.Application.DTOs;
using Kembiralt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kembiralt.Api.Controllers;

/// <summary>
/// Contratações de pacotes e ciclo de vida do pagamento.
/// </summary>
[ApiController]
[Route("api/contratacoes")]
public class ContratacoesController : ControllerBase
{
    private readonly ContratacaoService _service;
    public ContratacoesController(ContratacaoService service) => _service = service;

    /// <summary>
    /// Cria uma contratação e inicia o pagamento na forma escolhida.
    /// </summary>
    /// <remarks>
    /// O cliente envia apenas o <c>pacoteId</c>, os dados da empresa, a forma
    /// de pagamento e as parcelas — nenhum preço. O valor é buscado no banco
    /// e, no cartão de crédito, o parcelamento (1 a 3x sem juros) é calculado
    /// e validado no backend. Número completo e CVV do cartão nunca são
    /// gravados; só os 4 últimos dígitos.
    ///
    /// O header <c>Idempotency-Key</c> é obrigatório: repetir a requisição com
    /// a mesma chave retorna a contratação existente com 200, sem duplicar.
    /// </remarks>
    /// <param name="request">Dados da empresa, forma de pagamento e parcelas.</param>
    /// <param name="chaveIdempotencia">Chave única da tentativa, gerada pelo cliente.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <response code="201">Contratação criada e pagamento iniciado.</response>
    /// <response code="200">Chave de idempotência repetida: contratação existente retornada.</response>
    /// <response code="400">Dados inválidos (CNPJ, cartão, parcelas fora de 1–3 ou parcelamento fora do crédito).</response>
    /// <response code="404">Pacote não encontrado ou inativo.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContratacaoResponse>> Criar(
        CriarContratacaoRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? chaveIdempotencia,
        CancellationToken cancellationToken)
    {
        var (resposta, nova) = await _service.CriarAsync(request, chaveIdempotencia, cancellationToken);
        return nova
            ? CreatedAtAction(nameof(Obter), new { id = resposta.Id }, resposta)
            : Ok(resposta);
    }

    /// <summary>
    /// Consulta uma contratação e o status atual do pagamento.
    /// </summary>
    /// <remarks>
    /// Usado pela tela de status, que consulta a cada 5 segundos até um
    /// estado final (paga, cancelada ou falhou).
    /// </remarks>
    /// <param name="id">Identificador da contratação.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <response code="200">Contratação encontrada.</response>
    /// <response code="404">Contratação não encontrada.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContratacaoResponse>> Obter(Guid id, CancellationToken cancellationToken) =>
        Ok(await _service.ObterAsync(id, cancellationToken));

    /// <summary>
    /// Cancela uma contratação que ainda aguarda pagamento.
    /// </summary>
    /// <remarks>
    /// Estados finais são protegidos: uma contratação já paga não pode ser
    /// cancelada e a tentativa retorna 409.
    /// </remarks>
    /// <param name="id">Identificador da contratação.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <response code="200">Contratação cancelada.</response>
    /// <response code="404">Contratação não encontrada.</response>
    /// <response code="409">Pagamento em estado final não aceita cancelamento.</response>
    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContratacaoResponse>> Cancelar(Guid id, CancellationToken cancellationToken) =>
        Ok(await _service.CancelarAsync(id, cancellationToken));

    /// <summary>
    /// Simula a aprovação ou recusa do pagamento (somente gateway mock).
    /// </summary>
    /// <remarks>
    /// Existe apenas para exercitar os estados finais em ambiente de teste,
    /// já que o pagamento padrão é uma simulação identificada. Com um
    /// gateway real ativo, retorna 409.
    /// </remarks>
    /// <param name="id">Identificador da contratação.</param>
    /// <param name="request">Resultado desejado: Aprovado ou Recusado.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <response code="200">Pagamento simulado e status atualizado.</response>
    /// <response code="404">Contratação não encontrada.</response>
    /// <response code="409">Simulação indisponível ou pagamento em estado final.</response>
    [HttpPost("{id:guid}/simular-pagamento")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContratacaoResponse>> SimularPagamento(
        Guid id, SimularPagamentoRequest request, CancellationToken cancellationToken) =>
        Ok(await _service.SimularPagamentoAsync(id, request.Resultado, cancellationToken));
}
