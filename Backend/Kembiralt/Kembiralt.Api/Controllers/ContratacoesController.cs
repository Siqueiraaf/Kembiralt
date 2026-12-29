using Kembiralt.Application.DTOs;
using Kembiralt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kembiralt.Api.Controllers;

[ApiController]
[Route("api/contratacoes")]
public class ContratacoesController : ControllerBase
{
    private readonly ContratacaoService _service;
    public ContratacoesController(ContratacaoService service) => _service = service;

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

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContratacaoResponse>> Obter(Guid id, CancellationToken cancellationToken) =>
        Ok(await _service.ObterAsync(id, cancellationToken));

    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContratacaoResponse>> Cancelar(Guid id, CancellationToken cancellationToken) =>
        Ok(await _service.CancelarAsync(id, cancellationToken));

    [HttpPost("{id:guid}/simular-pagamento")]
    [ProducesResponseType(typeof(ContratacaoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContratacaoResponse>> SimularPagamento(
        Guid id, SimularPagamentoRequest request, CancellationToken cancellationToken) =>
        Ok(await _service.SimularPagamentoAsync(id, request.Resultado, cancellationToken));
}