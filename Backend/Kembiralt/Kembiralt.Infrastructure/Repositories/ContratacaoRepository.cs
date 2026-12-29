using Kembiralt.Application.Interfaces;
using Kembiralt.Domain.Entities;
using Kembiralt.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kembiralt.Infrastructure.Repositories;

public class ContratacaoRepository : IContratacaoRepository
{
    private readonly KembiraltDbContext _context;

    public ContratacaoRepository(KembiraltDbContext context) => _context = context;

    public Task<Contratacao?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Contratacoes
            .Include(contratacao => contratacao.Pacote)
            .Include(contratacao => contratacao.Pagamento)
            .FirstOrDefaultAsync(contratacao => contratacao.Id == id, cancellationToken);

    public Task<Contratacao?> ObterPorChaveIdempotenciaAsync(string chave, CancellationToken cancellationToken) =>
        _context.Contratacoes
            .Include(contratacao => contratacao.Pacote)
            .Include(contratacao => contratacao.Pagamento)
            .FirstOrDefaultAsync(contratacao => contratacao.ChaveIdempotencia == chave, cancellationToken);

    public async Task AdicionarAsync(Contratacao contratacao, Pagamento pagamento,
        CancellationToken cancellationToken)
    {
        _context.Contratacoes.Add(contratacao);
        _context.Pagamentos.Add(pagamento);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task SalvarAsync(CancellationToken cancellationToken) => _context.SaveChangesAsync(cancellationToken);
}
