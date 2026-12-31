using Kembiralt.Application.DTOs;
using Kembiralt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kembiralt.Api.Controllers;

/// <summary>
/// Pacotes de serviços disponíveis para contratação.
/// </summary>
[ApiController]
[Route("api/pacotes")]
public class PacotesController : ControllerBase
{
    private readonly PacoteService _service;

    public PacotesController(PacoteService service) => _service = service;

    /// <summary>
    /// Lista os pacotes ativos com os preços vindos do banco.
    /// </summary>
    /// <remarks>
    /// O preço mora no backend: <c>precoMensal</c> é o valor mensal em
    /// centavos (ex.: 149000 = R$ 1.490,00) e o frontend apenas exibe o que
    /// a API retorna, sem nenhum valor fixo no cliente.
    /// </remarks>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <response code="200">Lista de pacotes ativos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PacoteResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PacoteResponseDto>>> Listar(CancellationToken cancellationToken)
    {
        var pacotes = await _service.ListarAsync(cancellationToken);
        return Ok(pacotes);
    }
}
