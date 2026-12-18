using Irrigacao.Api.Infra.Configuration;
using Irrigacao.Api.Infra.Errors;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Irrigacao.Api.Setup;

public static class ApiConfig
{
    public const string ReadyHealthCheckTag = "ready";

    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services
            .AddOptions<ServiceOptions>()
            .BindConfiguration(ServiceOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddHealthChecks();

        return services;
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseExceptionHandler();

        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks(
            "/health/ready",
            new HealthCheckOptions
            {
                Predicate = registration => registration.Tags.Contains(ReadyHealthCheckTag),
            }
        );

        return app;
    }
}
