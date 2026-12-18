using Irrigacao.Api.Infra.Configuration;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Errors;
using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Outbox;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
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

        services.AddExceptionHandler<SqlServerExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddHealthChecks();
        services.AddIntegrations();

        services.AddSecurity();
        services.AddIrrigacaoData();
        services.AddOutboxPublisher();

        services.AddControllers().AddServiceJsonOptions().AddBoundaryValidation();
        services.AddMediator(typeof(ApiConfig).Assembly);
        services.AddUrlSegmentApiVersioning().AddApiDocumentation();

        return services;
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false })
            .AllowAnonymous();
        app.MapHealthChecks(
                "/health/ready",
                new HealthCheckOptions
                {
                    Predicate = registration => registration.Tags.Contains(ReadyHealthCheckTag),
                }
            )
            .AllowAnonymous();

        app.MapControllers();
        app.MapApiDocumentation();

        return app;
    }
}
