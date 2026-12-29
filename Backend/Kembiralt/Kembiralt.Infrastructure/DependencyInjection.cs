using Kembiralt.Application.Interfaces;
using Kembiralt.Infrastructure.Data;
using Kembiralt.Infrastructure.Gateways;
using Kembiralt.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kembiralt.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<KembiraltDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IPacoteRepository, PacoteRepository>();
        services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
        services.AddScoped<IGatewayPagamento, MockGatewayPagamento>();
        return services;
    }
}
