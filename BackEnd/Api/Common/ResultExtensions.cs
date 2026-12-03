using CSharpFunctionalExtensions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Common;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this UnitResult<Error> r, string successMessage) =>
        r.IsSuccess ? new OkObjectResult(new ApiResponse(successMessage)) : Problem(r.Error);

    public static IActionResult ToActionResult<T>(this Result<T, Error> r, string successMessage) =>
        r.IsSuccess ? new OkObjectResult(new ApiResponse<T>(successMessage, r.Value)) : Problem(r.Error);

    public static IActionResult ToCreatedResult<T>(this Result<T, Error> r, Func<T, string> location, string successMessage) =>
        r.IsSuccess ? new CreatedResult(location(r.Value), new ApiResponse<T>(successMessage, r.Value)) : Problem(r.Error);

    static ObjectResult Problem(Error e)
    {
        var status = e.Type switch
        {
            ErrorType.Validation => 400,
            ErrorType.Unauthorized => 401,
            ErrorType.Forbidden => 403,
            ErrorType.NotFound => 404,
            ErrorType.Conflict => 409,
            _ => 500
        };
        var pd = new ProblemDetails { Status = status, Title = e.Message };
        if (e.Fields != null) pd.Extensions["errors"] = e.Fields;
        return new ObjectResult(pd) { StatusCode = status, ContentTypes = { "application/problem+json" } };
    }
}
