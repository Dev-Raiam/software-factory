namespace Irrigacao.Api.Infra.Tenancy;

public sealed class NoCurrentTenant : ICurrentTenant
{
    public Guid? ContaId => null;
}
