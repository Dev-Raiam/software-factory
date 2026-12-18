using Irrigacao.Api.Infra.Integrations.Automacao;
using Irrigacao.Api.Infra.Integrations.FiltrosRetencao;
using Irrigacao.Api.Infra.Integrations.FiltrosSeguranca;
using Irrigacao.Api.Infra.Integrations.Setores;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace Irrigacao.Api.Infra.Integrations;

public static class IntegrationsRegistration
{
    private const string ResiliencePipelineName = "integration";

    public static IServiceCollection AddIntegrations(this IServiceCollection services)
    {
        services.AddGateway<IAutomacaoGateway, HttpAutomacaoGateway, AutomacaoOptions>(
            AutomacaoOptions.SectionName
        );
        services.AddGateway<ISetoresGateway, HttpSetoresGateway, SetoresOptions>(
            SetoresOptions.SectionName
        );
        services.AddGateway<
            IFiltrosRetencaoGateway,
            HttpFiltrosRetencaoGateway,
            FiltrosRetencaoOptions
        >(FiltrosRetencaoOptions.SectionName);
        services.AddGateway<
            IFiltrosSegurancaGateway,
            HttpFiltrosSegurancaGateway,
            FiltrosSegurancaOptions
        >(FiltrosSegurancaOptions.SectionName);

        return services;
    }

    private static void AddGateway<TGateway, TImplementation, TOptions>(
        this IServiceCollection services,
        string sectionName
    )
        where TGateway : class
        where TImplementation : class, TGateway
        where TOptions : IntegrationOptions
    {
        services
            .AddOptions<TOptions>()
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .Validate(
                options => options.HasAbsoluteHttpBaseUrl(),
                $"{sectionName}:BaseUrl deve ser uma URI absoluta http ou https."
            )
            .ValidateOnStart();

        services
            .AddHttpClient<TGateway, TImplementation>(
                (serviceProvider, client) =>
                    client.BaseAddress = Options<TOptions>(serviceProvider).BaseAddress()
            )
            .AddResilienceHandler(
                ResiliencePipelineName,
                (pipeline, context) =>
                    pipeline.AddIntegrationResilience(Options<TOptions>(context.ServiceProvider))
            );
    }

    private static TOptions Options<TOptions>(IServiceProvider serviceProvider)
        where TOptions : class => serviceProvider.GetRequiredService<IOptions<TOptions>>().Value;

    private static void AddIntegrationResilience(
        this ResiliencePipelineBuilder<HttpResponseMessage> pipeline,
        IntegrationOptions options
    )
    {
        pipeline.AddTimeout(options.TotalTimeout);
        if (options.MaxRetryAttempts > 0)
        {
            pipeline.AddRetry(
                new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = options.MaxRetryAttempts,
                    Delay = options.RetryBaseDelay,
                    BackoffType = DelayBackoffType.Exponential,
                }
            );
        }
        pipeline.AddTimeout(options.AttemptTimeout);
    }
}
