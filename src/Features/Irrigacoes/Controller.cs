using System.ComponentModel;
using Asp.Versioning;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Api.Features.Irrigacoes;

[ApiVersion("1.0")]
[Route("v{version:apiVersion}/irrigacoes")]
[Tags("Irrigações")]
public sealed class IrrigacoesController(IMediator mediator) : MediatorController(mediator)
{
    [HttpPost]
    [Authorize(Policy = Funcionalidades.AdicionarIrrigacao)]
    [Description(
        "Adiciona uma irrigação ativa na conta do token e solicita a criação dos setores e filtros informados."
    )]
    [ProducesResponseType<Resumo>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        ResponseResult.ProblemJsonMediaType
    )]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status409Conflict,
        ResponseResult.ProblemJsonMediaType
    )]
    public Task<IActionResult> Adicionar([FromBody] AdicionarIrrigacao request) => Send(request);
}
