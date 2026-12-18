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
    [HttpGet("existencia")]
    [Authorize(Policy = Funcionalidades.GerenciarIrrigacoes)]
    [Description("Informa se a conta do token tem alguma irrigação, ativa ou arquivada.")]
    [ProducesResponseType<Existencia>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> ObterExistencia([FromQuery] ObterExistencia request) =>
        Send(request);

    [HttpGet]
    [Authorize(Policy = Funcionalidades.GerenciarIrrigacoes)]
    [Description(
        "Lista as irrigações da conta do token, paginadas, por agrupamento, ordenação e termo de pesquisa."
    )]
    [ProducesResponseType<IReadOnlyList<Listagem>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        ResponseResult.ProblemJsonMediaType
    )]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> ObterIrrigacoes([FromQuery] ObterIrrigacoes request) =>
        Send(request);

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

    [HttpPut("{irrigacaoId:Guid}/identificacao")]
    [Authorize(Policy = Funcionalidades.AlterarIdentificacao)]
    [Description(
        "Altera a identificação de uma irrigação da conta, ativa ou arquivada, mantendo-a única na conta."
    )]
    [ProducesResponseType<Resumo>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest,
        ResponseResult.ProblemJsonMediaType
    )]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status404NotFound,
        ResponseResult.ProblemJsonMediaType
    )]
    [ProducesResponseType<ProblemDetails>(
        StatusCodes.Status409Conflict,
        ResponseResult.ProblemJsonMediaType
    )]
    public Task<IActionResult> AlterarIdentificacao(
        [FromRoute] Guid irrigacaoId,
        [FromBody] AlterarIdentificacao request
    ) =>
        Send(
            new AlterarIdentificacao
            {
                IrrigacaoId = irrigacaoId,
                Identificacao = request.Identificacao,
            }
        );
}
