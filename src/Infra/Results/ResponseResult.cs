using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Api.Infra.Results;

public sealed class ResponseResult
{
    public const string ProblemJsonMediaType = "application/problem+json";
    public const string BadRequestTitle = "Um ou mais campos são inválidos.";
    public const string NotFoundTitle = "Recurso não encontrado.";
    public const string ConflictTitle = "Conflito com o estado atual do recurso.";

    private const string BadRequestType = "https://tools.ietf.org/html/rfc9110#section-15.5.1";
    private const string NotFoundType = "https://tools.ietf.org/html/rfc9110#section-15.5.5";
    private const string ConflictType = "https://tools.ietf.org/html/rfc9110#section-15.5.10";

    private ResponseResult(int statusCode, object? value, string? location)
    {
        StatusCode = statusCode;
        Value = value;
        Location = location;
    }

    public int StatusCode { get; }

    public object? Value { get; }

    public string? Location { get; }

    public static ResponseResult Ok(object value) =>
        new(StatusCodes.Status200OK, value, location: null);

    public static ResponseResult Created(string location, object value) =>
        new(StatusCodes.Status201Created, value, location);

    public static ResponseResult NoContent() =>
        new(StatusCodes.Status204NoContent, value: null, location: null);

    public static ResponseResult BadRequest(IEnumerable<KeyValuePair<string, string[]>> errors) =>
        new(
            StatusCodes.Status400BadRequest,
            new ValidationProblemDetails(CamelCaseKeys(errors))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = BadRequestTitle,
                Type = BadRequestType,
            },
            location: null
        );

    public static ResponseResult NotFound(string message) =>
        new(
            StatusCodes.Status404NotFound,
            new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = NotFoundTitle,
                Type = NotFoundType,
                Detail = message,
            },
            location: null
        );

    public static ResponseResult Conflict(string message) =>
        new(
            StatusCodes.Status409Conflict,
            new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = ConflictTitle,
                Type = ConflictType,
                Detail = message,
            },
            location: null
        );

    public static string CamelCaseFieldName(string field) =>
        string.Join('.', field.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));

    public IActionResult ToActionResult() =>
        Value switch
        {
            null => new StatusCodeResult(StatusCode),
            ProblemDetails problem => new ObjectResult(problem)
            {
                StatusCode = StatusCode,
                ContentTypes = { ProblemJsonMediaType },
            },
            _ when Location is not null => new CreatedResult(Location, Value),
            _ => new ObjectResult(Value) { StatusCode = StatusCode },
        };

    private static Dictionary<string, string[]> CamelCaseKeys(
        IEnumerable<KeyValuePair<string, string[]>> errors
    ) =>
        errors
            .GroupBy(error => CamelCaseFieldName(error.Key), StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.SelectMany(error => error.Value).ToArray(),
                StringComparer.Ordinal
            );
}
