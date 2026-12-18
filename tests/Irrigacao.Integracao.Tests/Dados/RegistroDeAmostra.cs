using Irrigacao.Api.Infra.Tenancy;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class RegistroDeAmostra : ITenant
{
    private RegistroDeAmostra() { }

    public Guid Id { get; private set; }

    public Guid ContaId { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public static RegistroDeAmostra Criar(string nome) =>
        new() { Id = Guid.NewGuid(), Nome = nome };

    public static RegistroDeAmostra CriarNaConta(Guid contaId, string nome) =>
        new()
        {
            Id = Guid.NewGuid(),
            ContaId = contaId,
            Nome = nome,
        };

    public static RegistroDeAmostra Reconstruir(Guid id, Guid contaId, string nome) =>
        new()
        {
            Id = id,
            ContaId = contaId,
            Nome = nome,
        };

    public void Renomear(string nome) => Nome = nome;
}
