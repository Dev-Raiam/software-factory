using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Arquitetura.Tests.Fixtures.Controllers;

public sealed class SoMediatorController(IMediator mediator) : MediatorController(mediator)
{
    public IActionResult Obter() => Ok();
}

[ApiController]
public sealed class ComContextoController(IrrigacaoDbContext context) : ControllerBase
{
    public IActionResult Obter() => Ok(context.CurrentContaId);
}

[ApiController]
public sealed class ComUnidadeDeTrabalhoController(IUnitOfWork<IrrigacaoDbContext> unitOfWork)
    : ControllerBase
{
    public IActionResult Obter() => Ok(unitOfWork.Context.CurrentContaId);
}

[ApiController]
public sealed class ContextoNaAcaoController : ControllerBase
{
    public IActionResult Obter([FromServices] IrrigacaoDbContext context) =>
        Ok(context.CurrentContaId);
}
