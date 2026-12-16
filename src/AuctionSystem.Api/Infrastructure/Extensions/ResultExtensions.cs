using AuctionSystem.Api.Domain.Errors;
using FluentResults;

namespace AuctionSystem.Api.Infrastructure.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblem(this ResultBase result)
    {
        var error = (DomainError)result.Errors[0];
        var status = error switch
        {
            InvalidCredentialsError => StatusCodes.Status401Unauthorized,
            AuctionNotFoundError => StatusCodes.Status404NotFound,
            EmailTokenError or BidConflictError => StatusCodes.Status409Conflict,
            AuctionClosedError => StatusCodes.Status410Gone,
            _ => StatusCodes.Status422UnprocessableEntity
        };
        
        return TypedResults.Problem(
            detail: error.Message, 
            statusCode:status,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code});
    }
}