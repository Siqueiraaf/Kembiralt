using Kembiralt.Domain.Entities;

namespace Kembiralt.Application.Interfaces;

public interface IPacoteRepository
{
    Task<IReadOnlyList<Pacote>> ListarAtivosAsync(CancellationToken cancellationToken);
    Task<Pacote?> ObterAtivoPorIdAsync(int id, CancellationToken cancellationToken);
}
