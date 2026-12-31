using Kembiralt.Application.DTOs;
using Kembiralt.Application.Interfaces;

namespace Kembiralt.Application.Services;

public class PacoteService
{
    private readonly IPacoteRepository _repository;

    public PacoteService(IPacoteRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<PacoteResponseDto>> ListarAsync(CancellationToken cancellationToken)
    {
        var pacotes = await _repository.ListarAtivosAsync(cancellationToken);

        return pacotes
            .Select(pacote => new PacoteResponseDto(
                pacote.Id,
                pacote.Nome,
                pacote.Nivel,
                pacote.Descricao,
                pacote.PrecoMensal,
                pacote.ItensTexto.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
            .ToList();
    }
}