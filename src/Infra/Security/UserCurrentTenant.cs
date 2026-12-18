using Irrigacao.Api.Infra.Tenancy;

namespace Irrigacao.Api.Infra.Security;

public sealed class UserCurrentTenant(IUser user) : ICurrentTenant
{
    public Guid? ContaId => user.ContaId;
}
