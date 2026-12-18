using Irrigacao.Api.Infra.Results;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Api.Infra.Mediator;

[ApiController]
public abstract class MediatorController(IMediator mediator) : ControllerBase
{
    protected async Task<IActionResult> Send(Command command)
    {
        var validationErrors = command
            .Validate()
            .SelectMany(result =>
                MemberNamesOrEmpty(result.MemberNames)
                    .Select(member =>
                        KeyValuePair.Create(
                            member,
                            new[]
                            {
                                result.ErrorMessage
                                    ?? BoundaryValidationMvcBuilderExtensions.InvalidValueMessage,
                            }
                        )
                    )
            )
            .ToList();

        if (validationErrors.Count > 0)
        {
            return ResponseResult.BadRequest(validationErrors).ToActionResult();
        }

        var result = await mediator.Send(command, HttpContext.RequestAborted);
        return result.ToActionResult();
    }

    protected async Task<IActionResult> Send(Query query)
    {
        var result = await mediator.Send(query, HttpContext.RequestAborted);
        return result.ToActionResult();
    }

    private static IEnumerable<string> MemberNamesOrEmpty(IEnumerable<string> memberNames)
    {
        var names = memberNames.ToList();
        return names.Count > 0 ? names : [string.Empty];
    }
}
