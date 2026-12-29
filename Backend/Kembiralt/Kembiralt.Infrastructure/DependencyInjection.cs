using Kembiralt.Application.Interfaces;
using Kembiralt.Infrastructure.Data;
using Kembiralt.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<KembiraltDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IPacoteRepository, PacoteRepository>();
        return services;
    }
}
