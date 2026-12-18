using System.ComponentModel;
using Asp.Versioning;
using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Security;
using Irrigacao.Integracao.Tests.Features.RegistroDeAmostra.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Integracao.Tests.Features.RegistroDeAmostra;

[ApiVersion("1.0")]
[Route("v{version:apiVersion}/registros-de-amostra")]
[Tags("Registros de amostra")]
[Authorize(Policy = Funcionalidades.GerenciarIrrigacoes)]
public sealed class RegistroDeAmostraController(IMediator mediator) : MediatorController(mediator)
{
    [HttpPost]
    [Description("Adiciona um registro de amostra na conta do token.")]
    [ProducesResponseType<Resumo>(StatusCodes.Status201Created)]
    public Task<IActionResult> Adicionar([FromBody] AdicionarRegistroDeAmostra request) =>
        Send(request);

    [HttpGet]
    [Description("Lista os registros de amostra da conta do token.")]
    [ProducesResponseType<IReadOnlyList<Resumo>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Obter([FromQuery] ObterRegistrosDeAmostra request) => Send(request);
}
