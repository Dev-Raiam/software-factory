using Irrigacao.Api.Infra.Results;

namespace Irrigacao.Api.Infra.Mediator;

public abstract class RequestHandler
{
    private readonly List<KeyValuePair<string, string[]>> errors = [];

    public bool HasErrors => errors.Count > 0;

    public void AddError(string field, string message) =>
        errors.Add(KeyValuePair.Create(field, new[] { message }));

    public ResponseResult BadRequestFromErrors() => ResponseResult.BadRequest(errors);
}
