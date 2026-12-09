using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManager.Api.Extensions;

public static class ValidationExtensions
{
    public static ProblemHttpResult ToProblem(this ValidationResult validationResult)
    {
        return TypedResults.Problem(
                new ValidationProblemDetails(validationResult.ToDictionary())
                {
                    Status = StatusCodes.Status400BadRequest
                }
            );
    }
}
