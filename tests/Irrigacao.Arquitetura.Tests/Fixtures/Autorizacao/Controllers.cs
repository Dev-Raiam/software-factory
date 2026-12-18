using Irrigacao.Api.Infra.Mediator;
using Irrigacao.Api.Infra.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Arquitetura.Tests.Fixtures.Autorizacao;

public sealed class SemPoliticaController(IMediator mediator) : MediatorController(mediator)
{
    public IActionResult Obter() => Ok();
}

[Authorize]
public sealed class AutorizadoSemPoliticaController(IMediator mediator)
    : MediatorController(mediator)
{
    public IActionResult Obter() => Ok();
}

[Authorize(Policy = Funcionalidades.GerenciarIrrigacoes)]
public sealed class ComPoliticaController(IMediator mediator) : MediatorController(mediator)
{
    public IActionResult Obter() => Ok();
}

public sealed class PoliticaNaAcaoController(IMediator mediator) : MediatorController(mediator)
{
    [Authorize(Policy = Funcionalidades.DetalhesIrrigacao)]
    public IActionResult Obter() => Ok();
}

[AllowAnonymous]
public sealed class AnonimoController(IMediator mediator) : MediatorController(mediator)
{
    public IActionResult Obter() => Ok();
}
