using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Api.Infra.Errors;

public sealed partial class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger
) : IExceptionHandler
{
    public const string InternalErrorTitle = "Erro interno do servidor.";
    public const string InternalErrorType = "https://tools.ietf.org/html/rfc9110#section-15.6.1";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        LogUnhandledException(
            logger,
            exception,
            httpContext.Request.Method,
            httpContext.Request.Path
        );

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = InternalErrorTitle,
                    Type = InternalErrorType,
                },
            }
        );
    }

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Exceção não tratada ao processar {Method} {Path}."
    )]
    private static partial void LogUnhandledException(
        ILogger logger,
        Exception exception,
        string method,
        string path
    );
}
