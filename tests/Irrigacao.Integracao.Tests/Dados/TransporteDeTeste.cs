using Irrigacao.Api.Infra.Outbox;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class TransporteDeTeste : IOutboxTransport
{
    public int FalhasRestantes { get; set; }

    public int Chamadas { get; private set; }

    public List<(Guid Id, string Contrato, string Payload)> Recebidos { get; } = [];

    public Task Send(
        Guid eventId,
        string contractName,
        string payload,
        CancellationToken cancellationToken
    )
    {
        Chamadas++;
        if (FalhasRestantes > 0)
        {
            FalhasRestantes--;
            throw new InvalidOperationException("Falha simulada do transporte.");
        }

        Recebidos.Add((eventId, contractName, payload));
        return Task.CompletedTask;
    }
}
