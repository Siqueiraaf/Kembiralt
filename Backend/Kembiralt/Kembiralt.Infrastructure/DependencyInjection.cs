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

        if (string.Equals(gateway, "pagsmile", StringComparison.OrdinalIgnoreCase))
        {
            var appId = Environment.GetEnvironmentVariable("PAGSMILE_APP_ID");
            var securityKey = Environment.GetEnvironmentVariable("PAGSMILE_SECURITY_KEY");

            if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(securityKey))
                throw new InvalidOperationException(
                    "PAYMENT_GATEWAY=pagsmile exige PAGSMILE_APP_ID e PAGSMILE_SECURITY_KEY no ambiente.");

            var baseUrl = Environment.GetEnvironmentVariable("PAGSMILE_BASE_URL")
                ?? "https://gateway-test.pagsmile.com";
            var notifyUrl = Environment.GetEnvironmentVariable("PAGSMILE_NOTIFY_URL");

            services.AddScoped<IGatewayPagamento>(_ =>
                new PagsmileGatewayPagamento(baseUrl, appId, securityKey, notifyUrl));
        }
        else
        {
            services.AddScoped<IGatewayPagamento, MockGatewayPagamento>();
        }
        return services;
    }
}
