namespace Irrigacao.Integracao.Tests.Dados;

public sealed class BancoSemEsquema : BancoDeTestes
{
    protected override Task CriarEsquema() => Task.CompletedTask;
}
