using Irrigacao.Api.Infra.Results;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Api.Infra.Errors;

public sealed class SqlServerExceptionHandler(IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public const string DuplicateMessage = "Já existe um registro com os mesmos dados.";
    public const string InUseField = "id";
    public const string InUseMessage =
        "O registro está em uso e não pode ser removido. Arquive-o em vez de removê-lo.";

    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private const int ForeignKeyViolation = 547;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        if (
            exception is not DbUpdateException { InnerException: SqlException sqlException } update
            || ResultFor(update, sqlException) is not { } result
            || result.Value is not ProblemDetails problem
        )
        {
            return false;
        }

        httpContext.Response.StatusCode = result.StatusCode;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problem }
        );
    }

    private static ResponseResult? ResultFor(DbUpdateException update, SqlException sqlException) =>
        sqlException.Number switch
        {
            UniqueIndexViolation or UniqueConstraintViolation => ResponseResult.Conflict(
                DuplicateMessage
            ),
            ForeignKeyViolation when IsDeletion(update) => ResponseResult.BadRequest([
                KeyValuePair.Create(InUseField, new[] { InUseMessage }),
            ]),
            _ => null,
        };

    private static bool IsDeletion(DbUpdateException update) =>
        update.Entries.Count > 0 && update.Entries.All(entry => entry.State == EntityState.Deleted);
}
