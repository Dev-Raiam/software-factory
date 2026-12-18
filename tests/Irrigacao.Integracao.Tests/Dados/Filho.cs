namespace Irrigacao.Integracao.Tests.Dados;

public sealed class Filho
{
    private Filho() { }

    public Guid Id { get; private set; }

    public Guid PaiId { get; private set; }

    public static Filho Criar(Guid paiId) => new() { Id = Guid.NewGuid(), PaiId = paiId };
}
