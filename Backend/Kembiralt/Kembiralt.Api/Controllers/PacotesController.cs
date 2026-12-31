using Kembiralt.Application.DTOs;
using Kembiralt.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kembiralt.Api.Controllers;

[ApiController]
[Route("api/pacotes")]
public class PacotesController : ControllerBase
{
    private readonly PacoteService _service;

    public PacotesController(PacoteService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PacoteResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PacoteResponseDto>>> Listar(CancellationToken cancellationToken)
    {
        var pacotes = await _service.ListarAsync(cancellationToken);
        return Ok(pacotes);
    }
}
