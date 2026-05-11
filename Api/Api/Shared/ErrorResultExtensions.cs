using Domain.Shared;

namespace Api.Shared;

public static class ErrorResultExtensions
{
    public static IResult ToErrorResult(this Error error)
    {
        return Results.Problem(
            statusCode: error.HttpErrorCode,
            title: error.Title,
            detail: error.Detail);
    }
}
