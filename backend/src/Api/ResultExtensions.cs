using SharedKernel;

namespace Api;

public static class ResultExtensions
{
    /// <summary>
    /// Converts a result to an HTTP response: 200 with the value (or <paramref name="onSuccess"/> if provided)
    /// when it succeeded, ProblemDetails when it failed.
    /// </summary>
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult>? onSuccess = null)
    {
        if (!result.IsSuccess)
        {
            return ToProblem(result.Error);
        }

        return onSuccess is null ? Results.Ok(result.Value) : onSuccess(result.Value);
    }

    private static IResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Invalid => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            _ => throw new InvalidOperationException($"Unhandled error type: {error.Type}")
        };
        var extensions = new Dictionary<string, object?> { ["code"] = error.Code };

        return error.Fields is null
            ? Results.Problem(detail: error.Message, statusCode: statusCode, extensions: extensions)
            : Results.ValidationProblem(
                error.Fields,
                detail: error.Message,
                statusCode: statusCode,
                title: "Validation failed",
                extensions: extensions);
    }
}
