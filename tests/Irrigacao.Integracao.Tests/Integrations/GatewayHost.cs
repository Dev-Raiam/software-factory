using Irrigacao.Api.Infra.Integrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class GatewayHost : IDisposable
{
    public const string AutomacaoBaseUrl = "http://automacao.teste/api";
    public const string SetoresBaseUrl = "http://setores.teste/api";
    public const string FiltrosRetencaoBaseUrl = "http://filtros-retencao.teste/api";
    public const string FiltrosSegurancaBaseUrl = "http://filtros-seguranca.teste/api";

    private const string FastRetryBaseDelay = "00:00:00.010";

    private static readonly Dictionary<string, string?> DefaultSettings = new()
    {
        ["Integrations:Automacao:BaseUrl"] = AutomacaoBaseUrl,
        ["Integrations:Automacao:RetryBaseDelay"] = FastRetryBaseDelay,
        ["Integrations:Setores:BaseUrl"] = SetoresBaseUrl,
        ["Integrations:Setores:RetryBaseDelay"] = FastRetryBaseDelay,
        ["Integrations:FiltrosRetencao:BaseUrl"] = FiltrosRetencaoBaseUrl,
        ["Integrations:FiltrosRetencao:RetryBaseDelay"] = FastRetryBaseDelay,
        ["Integrations:FiltrosSeguranca:BaseUrl"] = FiltrosSegurancaBaseUrl,
        ["Integrations:FiltrosSeguranca:RetryBaseDelay"] = FastRetryBaseDelay,
    };

    private readonly ServiceProvider provider;

    public GatewayHost(
        StubHttpMessageHandler handler,
        IReadOnlyDictionary<string, string?>? settings = null
    )
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(DefaultSettings)
            .AddInMemoryCollection(settings ?? new Dictionary<string, string?>())
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.ConfigureHttpClientDefaults(client =>
            client.ConfigurePrimaryHttpMessageHandler(() => handler)
        );
        services.AddIntegrations();
        provider = services.BuildServiceProvider();
    }

    public TGateway Gateway<TGateway>()
        where TGateway : notnull => provider.GetRequiredService<TGateway>();

    public void Dispose() => provider.Dispose();
}
