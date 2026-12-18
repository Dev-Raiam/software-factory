namespace Irrigacao.Infra.Tests.Fixtures;

public abstract class Forma;

public sealed class Circulo : Forma
{
    public double Raio { get; init; }
}

public sealed class Quadrado : Forma
{
    public double Lado { get; init; }
}
