using System.Text.Json;
using Irrigacao.Api.Infra.Json;
using Polly.Timeout;

namespace Irrigacao.Api.Infra.Integrations;

internal static class IntegrationHttpClientExtensions
{
    public static async Task<TResponse?> SendForJsonAsync<TResponse>(
        this HttpClient httpClient,
        HttpMethod method,
        string relativeUri,
        HttpContent? content,
        CancellationToken cancellationToken
    )
        where TResponse : class
    {
        using var request = new HttpRequestMessage(method, relativeUri) { Content = content };
        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<TResponse>(
                ServiceJsonOptions.Default,
                cancellationToken
            );
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
            when (exception
                    is HttpRequestException
                        or TimeoutRejectedException
                        or JsonException
                        or InvalidOperationException
                        or NotSupportedException
                        or OperationCanceledException
            )
        {
            return null;
        }
    }
}
