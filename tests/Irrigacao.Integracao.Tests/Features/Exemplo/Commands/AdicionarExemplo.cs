using System.ComponentModel.DataAnnotations;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Integracao.Tests.Features.Exemplo.Response;

namespace Irrigacao.Integracao.Tests.Features.Exemplo;

public sealed class AdicionarExemplo : Command
{
    public const string NomeReservado = "reservado";
    public const int NomeTamanhoMaximo = 50;

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(NomeTamanhoMaximo, ErrorMessage = "O nome deve ter no máximo 50 caracteres.")]
    public string Nome { get; init; } = string.Empty;

    public override IEnumerable<ValidationResult> Validate()
    {
        if (Nome == NomeReservado)
        {
            yield return new ValidationResult("O nome informado é reservado.", [nameof(Nome)]);
        }
    }

    internal sealed class Handler(ExemploStore store)
        : CommandHandler,
            ICommandHandler<AdicionarExemplo>
    {
        public Task<ResponseResult> Handle(
            AdicionarExemplo request,
            CancellationToken cancellationToken
        )
        {
            var resumo = new Resumo(Guid.NewGuid(), request.Nome);

            return Task.FromResult(
                store.TryAdd(resumo)
                    ? ResponseResult.Created($"/v1/exemplos/{resumo.Id}", resumo)
                    : ResponseResult.Conflict("Já existe um exemplo com este nome.")
            );
        }
    }
}
