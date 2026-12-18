using Irrigacao.Api.Infra.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Irrigacao.Api.Infra.Data;

public static class DataServiceCollectionExtensions
{
    public static IServiceCollection AddIrrigacaoData(this IServiceCollection services)
    {
        services
            .AddOptions<ConnectionStringOptions>()
            .BindConfiguration(ConnectionStringOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.TryAddScoped<ICurrentTenant, NoCurrentTenant>();
        services.AddDbContext<IrrigacaoDbContext>(
            (serviceProvider, options) =>
            {
                options.UseSqlServer(
                    serviceProvider
                        .GetRequiredService<IOptions<ConnectionStringOptions>>()
                        .Value.Irrigacao
                );

                if (serviceProvider.GetRequiredService<IHostEnvironment>().IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                }
            }
        );
        services.AddScoped<IUnitOfWork<IrrigacaoDbContext>, UnitOfWork<IrrigacaoDbContext>>();

        return services;
    }
}
