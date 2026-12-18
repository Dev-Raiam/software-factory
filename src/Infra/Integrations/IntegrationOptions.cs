using System.ComponentModel.DataAnnotations;

namespace Irrigacao.Api.Infra.Integrations;

public abstract class IntegrationOptions
{
    private const string MinimumTimeout = "00:00:00.010";
    private const string MaximumDuration = "1.00:00:00";

    [Required]
    public string BaseUrl { get; init; } = string.Empty;

    [Range(
        typeof(TimeSpan),
        MinimumTimeout,
        MaximumDuration,
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true
    )]
    public TimeSpan TotalTimeout { get; init; } = TimeSpan.FromSeconds(5);

    [Range(
        typeof(TimeSpan),
        MinimumTimeout,
        MaximumDuration,
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true
    )]
    public TimeSpan AttemptTimeout { get; init; } = TimeSpan.FromSeconds(2);

    [Range(0, 5)]
    public int MaxRetryAttempts { get; init; } = 2;

    [Range(
        typeof(TimeSpan),
        "00:00:00",
        MaximumDuration,
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true
    )]
    public TimeSpan RetryBaseDelay { get; init; } = TimeSpan.FromMilliseconds(200);

    public bool HasAbsoluteHttpBaseUrl() =>
        Uri.TryCreate(BaseUrl, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    public Uri BaseAddress() => new($"{BaseUrl.TrimEnd('/')}/", UriKind.Absolute);
}
