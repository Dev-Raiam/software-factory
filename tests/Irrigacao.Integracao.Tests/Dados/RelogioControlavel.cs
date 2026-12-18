namespace Irrigacao.Integracao.Tests.Dados;

public sealed class RelogioControlavel(DateTimeOffset inicio) : TimeProvider
{
    private DateTimeOffset agora = inicio;

    public override DateTimeOffset GetUtcNow() => agora;

    public void Avancar(TimeSpan intervalo) => agora += intervalo;
}
