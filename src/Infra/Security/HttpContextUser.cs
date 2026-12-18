using Microsoft.Extensions.Options;

namespace Irrigacao.Api.Infra.Security;

public sealed class HttpContextUser(
    IHttpContextAccessor httpContextAccessor,
    IOptions<ClaimTypesOptions> claimTypes
) : IUser
{
    public Guid? ContaId =>
        httpContextAccessor.HttpContext?.User is { Identity.IsAuthenticated: true } user
        && Guid.TryParse(user.FindFirst(claimTypes.Value.ContaId)?.Value, out var contaId)
            ? contaId
            : null;
}
