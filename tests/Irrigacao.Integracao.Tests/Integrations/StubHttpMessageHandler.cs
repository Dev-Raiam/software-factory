using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class StubHttpMessageHandler(
    Func<int, CancellationToken, Task<HttpResponseMessage>> respond
) : HttpMessageHandler
{
    private readonly ConcurrentQueue<RecordedRequest> requests = new();

    public IReadOnlyList<RecordedRequest> Requests => [.. requests];

    public static StubHttpMessageHandler Responding(
        params (HttpStatusCode Status, string Body)[] responses
    ) =>
        new(
            (attempt, _) =>
            {
                var (status, body) = responses[Math.Min(attempt, responses.Length - 1)];
                return Task.FromResult(
                    new HttpResponseMessage(status)
                    {
                        Content = new StringContent(body, Encoding.UTF8, "application/json"),
                    }
                );
            }
        );

    public static StubHttpMessageHandler RespondingOk(string body) =>
        Responding((HttpStatusCode.OK, body));

    public static StubHttpMessageHandler NeverAnswering() =>
        new(
            async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        );

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var body = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken);
        var attempt = requests.Count;
        requests.Enqueue(
            new RecordedRequest(
                request.Method,
                request.RequestUri!,
                request.Headers.Contains("Authorization"),
                body
            )
        );
        return await respond(attempt, cancellationToken);
    }
}
