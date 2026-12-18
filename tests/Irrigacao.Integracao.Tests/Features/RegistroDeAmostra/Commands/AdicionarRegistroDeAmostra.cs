using System.ComponentModel.DataAnnotations;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Integracao.Tests.Dados;
using Irrigacao.Integracao.Tests.Features.RegistroDeAmostra.Response;

namespace Irrigacao.Integracao.Tests.Features.RegistroDeAmostra;

public sealed class AdicionarRegistroDeAmostra : Command
{
    [Required]
    [MaxLength(100)]
    public string Nome { get; init; } = string.Empty;

    public Guid? ContaId { get; init; }

    internal sealed class Handler(ContextoDeTeste contexto)
        : CommandHandler,
            ICommandHandler<AdicionarRegistroDeAmostra>
    {
        public async Task<ResponseResult> Handle(
            AdicionarRegistroDeAmostra request,
            CancellationToken cancellationToken
        )
        {
            var registro = Dados.RegistroDeAmostra.Criar(request.Nome);
            contexto.Add(registro);
            await contexto.SaveChangesAsync(cancellationToken);

            return ResponseResult.Created(
                $"/v1/registros-de-amostra/{registro.Id}",
                new Resumo(registro.Id, registro.ContaId, registro.Nome)
            );
        }
    }
}
