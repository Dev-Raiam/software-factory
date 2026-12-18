using Irrigacao.Api.Domain.Entities.Irrigacao;

namespace Irrigacao.Api.Features.Irrigacoes.Response;

public sealed record Resumo(
    Guid Id,
    string Identificacao,
    EstadoCadastral EstadoCadastral,
    DateTimeOffset UltimaMovimentacao
);
