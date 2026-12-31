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
        var gateway = Environment.GetEnvironmentVariable("PAYMENT_GATEWAY");

        if (string.Equals(gateway, "asaas", StringComparison.OrdinalIgnoreCase))
        {
            var apiKey = Environment.GetEnvironmentVariable("ASAAS_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException(
                    "PAYMENT_GATEWAY=asaas exige ASAAS_API_KEY no ambiente.");

            var baseUrl = Environment.GetEnvironmentVariable("ASAAS_BASE_URL")
                ?? "https://api-sandbox.asaas.com/v3";

            services.AddScoped<IGatewayPagamento>(_ =>
                new AsaasGatewayPagamento(baseUrl, apiKey));
        }
        else
        {
            services.AddScoped<IGatewayPagamento, MockGatewayPagamento>();
        }
        return services;
    }
}
