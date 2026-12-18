using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Infra.Tests.Fixtures;

public sealed class RegistrarAmostra : Command
{
    internal sealed class Handler : CommandHandler, ICommandHandler<RegistrarAmostra>
    {
        public CancellationToken ReceivedToken { get; private set; }

        public Task<ResponseResult> Handle(
            RegistrarAmostra request,
            CancellationToken cancellationToken
        )
        {
            ReceivedToken = cancellationToken;
            return Task.FromResult(ResponseResult.NoContent());
        }
    }
}
