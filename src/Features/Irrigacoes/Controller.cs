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
    [HttpGet("{irrigacaoId:Guid}")]
    [Authorize(Policy = Funcionalidades.DetalhesIrrigacao)]
    [Description(
        "Obtém os detalhes de uma irrigação da conta: identificação, estado cadastral, situação da automação e as ações disponíveis e habilitadas."
    )]
    [ProducesResponseType<Detalhes>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound,
        ResponseResult.ProblemJsonMediaType
    )]
    public Task<IActionResult> Obter([FromRoute] ObterIrrigacao request) => Send(request);
}
