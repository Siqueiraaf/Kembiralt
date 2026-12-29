using Kembiralt.Domain.Entities;

namespace Kembiralt.Application.Interfaces;

public interface IContratacaoRepository
{
    Task<Contratacao?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Contratacao?> ObterPorChaveIdempotenciaAsync(string chave, CancellationToken cancellationToken);
    Task AdicionarAsync(Contratacao contratacao, Pagamento pagamento, CancellationToken cancellationToken);
    Task SalvarAsync(CancellationToken cancellationToken);
}
