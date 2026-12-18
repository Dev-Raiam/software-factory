using System.ComponentModel;
using Asp.Versioning;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Features.Exemplo.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Integracao.Tests.Features.Exemplo;

[ApiVersion("1.0")]
[Route("v{version:apiVersion}/exemplos")]
[Tags("Exemplos")]
[Authorize(Policy = Funcionalidades.GerenciarIrrigacoes)]
public sealed class ExemploController(IMediator mediator) : MediatorController(mediator)
{
    [HttpPost]
    [Description("Adiciona um exemplo com nome único.")]
    [ProducesResponseType<Resumo>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        ResponseResult.ProblemJsonMediaType
    )]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status409Conflict,
        ResponseResult.ProblemJsonMediaType
    )]
    public Task<IActionResult> Adicionar([FromBody] AdicionarExemplo request) => Send(request);

    [HttpGet]
    [Description("Lista os exemplos, paginados.")]
    [ProducesResponseType<IReadOnlyList<Resumo>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        ResponseResult.ProblemJsonMediaType
    )]
    public Task<IActionResult> Obter([FromQuery] ObterExemplos request) => Send(request);
}
