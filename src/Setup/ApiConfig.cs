using Irrigacao.Api.Infra.Configuration;
using Irrigacao.Api.Infra.Errors;
using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Versioning;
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
        services.AddIntegrations();

        services.AddControllers().AddServiceJsonOptions().AddBoundaryValidation();
        services.AddMediator(typeof(ApiConfig).Assembly);
        services.AddUrlSegmentApiVersioning().AddApiDocumentation();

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

        app.MapControllers();
        app.MapApiDocumentation();

        return app;
    }
}
