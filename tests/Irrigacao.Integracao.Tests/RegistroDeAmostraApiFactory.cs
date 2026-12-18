using Irrigacao.Integracao.Tests.Dados;

namespace Irrigacao.Integracao.Tests;

public sealed class RegistroDeAmostraApiFactory(BancoDeTestes banco) : ExemploApiFactory
{
    protected override string ConnectionStringDoContextoDeTeste => banco.ConnectionString;
}
