using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Api.Infra.Mediator;

public interface ICommandHandler<in TCommand>
    where TCommand : Command
{
    Task<ResponseResult> Handle(TCommand request, CancellationToken cancellationToken);
}
