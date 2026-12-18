using Irrigacao.Arquitetura.Tests.Fixtures.Respostas.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Arquitetura.Tests.Fixtures.Respostas;

public sealed record ModeloForaDeResponse(string Nome);

[ApiController]
public sealed class ValidoController : ControllerBase
{
    [ProducesResponseType<Resumo>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Obter() => Ok();

    [ProducesResponseType<IReadOnlyList<Resumo>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Listar() => Ok();

    [ProducesResponseType<Resumo[]>(StatusCodes.Status200OK)]
    public IActionResult ListarComoArray() => Ok();
}

[ApiController]
public sealed class ModeloDiretoController : ControllerBase
{
    [ProducesResponseType<ModeloForaDeResponse>(StatusCodes.Status200OK)]
    public IActionResult Obter() => Ok();
}

[ApiController]
public sealed class ColecaoController : ControllerBase
{
    [ProducesResponseType<List<ModeloForaDeResponse>>(StatusCodes.Status200OK)]
    public IActionResult Listar() => Ok();
}

[ApiController]
public sealed class ArrayController : ControllerBase
{
    [ProducesResponseType<ModeloForaDeResponse[]>(StatusCodes.Status200OK)]
    public IActionResult Listar() => Ok();
}

[ApiController]
[ProducesResponseType<ModeloForaDeResponse>(StatusCodes.Status200OK)]
public sealed class NivelDeClasseController : ControllerBase
{
    public IActionResult Obter() => Ok();
}
