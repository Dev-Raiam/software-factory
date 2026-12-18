namespace Irrigacao.Api.Infra.Tenancy;

public interface ICurrentTenant
{
    Guid? ContaId { get; }
}
