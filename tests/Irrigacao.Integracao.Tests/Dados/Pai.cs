namespace Irrigacao.Integracao.Tests.Dados;

public sealed class Pai
{
    private Pai() { }

    public Guid Id { get; private set; }

    public static Pai Criar(Guid id) => new() { Id = id };
}
