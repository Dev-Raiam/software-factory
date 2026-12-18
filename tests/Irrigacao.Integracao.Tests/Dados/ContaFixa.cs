using Irrigacao.Api.Infra.Tenancy;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class ContaFixa(Guid? contaId) : ICurrentTenant
{
    public Guid? ContaId => contaId;
}
