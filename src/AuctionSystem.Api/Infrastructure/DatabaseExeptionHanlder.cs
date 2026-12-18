using FluentResults;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AuctionSystem.Api.Infrastructure;

public class DatabaseExeptionHanlder : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var postgres = exception as PostgresException ?? exception.InnerException as PostgresException;

        var mapped = exception is DbUpdateConcurrencyException
            ? (409,"db.concurrency_conflict")
            : postgres?.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => (409, "db.unique_violation"),
                PostgresErrorCodes.LockNotAvailable => (503, "db.lock_timeout"),
                _ => (0, "")
            };

        if (mapped.Item1 == 0)
            return false;

        await Results.Problem(statusCode: mapped.Item1,
                title: "Request could not be completed",
                extensions: new Dictionary<string, object?> { ["code"] = mapped.Item1 })
            .ExecuteAsync(httpContext);
        
        return true;

    }
}