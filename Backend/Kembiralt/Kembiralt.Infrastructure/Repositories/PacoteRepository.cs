using Kembiralt.Application.Interfaces;
using Kembiralt.Domain.Entities;
using Kembiralt.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kembiralt.Infrastructure.Repositories;

public class PacoteRepository : IPacoteRepository
{
    private readonly KembiraltDbContext _context;

    public PacoteRepository(KembiraltDbContext context) => _context = context;

    public async Task<IReadOnlyList<Pacote>> ListarAtivosAsync(CancellationToken cancellationToken)
    {
        return await _context.Pacotes
            .AsNoTracking()
            .Where(pacote => pacote.Ativo)
            .OrderBy(pacote => pacote.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Pacote?> ObterAtivoPorIdAsync(int id, CancellationToken cancellationToken) =>
        _context.Pacotes.AsNoTracking()
            .FirstOrDefaultAsync(pacote => pacote.Id == id && pacote.Ativo, cancellationToken);
}
