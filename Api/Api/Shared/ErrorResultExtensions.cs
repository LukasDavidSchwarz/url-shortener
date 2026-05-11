
using Domain.Shared;

namespace Api.Shared;

public static class ErrorResultExtensions
{
    public static IResult ToErrorResult(this Error error) => Results.StatusCode(error.HttpErrorCode);
}
