using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class RegistrarAmostra : Command
{
    public string Nome { get; init; } = string.Empty;

    internal sealed class Handler(
        IUnitOfWork<IrrigacaoDbContext> unitOfWork,
        TimeProvider timeProvider
    ) : CommandHandler, ICommandHandler<RegistrarAmostra>
    {
        public async Task<ResponseResult> Handle(
            RegistrarAmostra request,
            CancellationToken cancellationToken
        )
        {
            var registro = RegistroDeAmostra.Criar(request.Nome);
            unitOfWork.Context.Set<RegistroDeAmostra>().Add(registro);
            AddEvent(AmostraCriada.De(registro, timeProvider.GetUtcNow()));

            await Commit(unitOfWork, cancellationToken);

            return ResponseResult.NoContent();
        }
    }
}
