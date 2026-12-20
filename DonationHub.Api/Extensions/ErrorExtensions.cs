using DonationHub.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Diagnostics;

namespace DonationHub.Api.Extensions
{
    public static class ErrorExtensions
    {
        public static int ToHttpStatusCode(this ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Validation =>
                    StatusCodes.Status400BadRequest,

                ErrorType.Unauthorized =>
                    StatusCodes.Status401Unauthorized,

                ErrorType.Forbidden =>
                    StatusCodes.Status403Forbidden,

                ErrorType.NotFound =>
                    StatusCodes.Status404NotFound,

                ErrorType.Conflict =>
                    StatusCodes.Status409Conflict,

                ErrorType.PayloadTooLarge =>
                    StatusCodes.Status413PayloadTooLarge,

                ErrorType.UnprocessableEntity =>
                    StatusCodes.Status422UnprocessableEntity,

                ErrorType.TooManyRequests =>
                    StatusCodes.Status429TooManyRequests,

                ErrorType.Failure =>
                    StatusCodes.Status500InternalServerError,

                _ => StatusCodes.Status500InternalServerError
            };
        }


        public static ProblemDetails ToProblemDetails(
    this Error error,
    HttpContext httpContext)
        {
            var statusCode = error.Type.ToHttpStatusCode();

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = statusCode == 500
                    ? "An unexpected error occurred."
                    : error.Message,
                Type = $"https://httpstatuses.io/{statusCode}"
            };

            problemDetails.Extensions["code"] = error.Code;

            problemDetails.Extensions["traceId"] =
                Activity.Current?.Id ?? httpContext.TraceIdentifier;

            if (error.Type == ErrorType.Validation)
            {
                problemDetails.Extensions["errors"] =
                    error is ValidationError validationError
                        ? validationError.FieldErrors
                        : new Dictionary<string, string[]>();
            }

            return problemDetails;
        }
    


    public static ObjectResult ToProblemDetailsResult(
    this Error error,
    HttpContext httpContext)
        {
            var problemDetails = error.ToProblemDetails(httpContext);

            var result = new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status
            };

            result.ContentTypes.Add("application/problem+json");

            return result;
        }




        public static void CustomizeFrameworkProblemDetails(
     ProblemDetailsContext context)
        {
            var problemDetails = context.ProblemDetails;

            var statusCode = problemDetails.Status
                ?? context.HttpContext.Response.StatusCode;

            problemDetails.Status = statusCode;

            // Identify actual validation errors
            var isValidationError =
                statusCode == StatusCodes.Status400BadRequest &&
                (
                    problemDetails is HttpValidationProblemDetails
                    ||
                    (
                        problemDetails.Extensions.TryGetValue(
                            "code", out var existingCode)
                        &&
                        existingCode is string code
                        &&
                        code == Errors.Validation.Failed.Code
                    )
                );

            problemDetails.Type =
                $"https://httpstatuses.io/{statusCode}";

            problemDetails.Title = statusCode >= 500
                ? "An unexpected error occurred."
                : problemDetails.Title
                    ?? ReasonPhrases.GetReasonPhrase(statusCode);

            if (statusCode >= 500)
            {
                problemDetails.Detail = null;
            }

            problemDetails.Extensions.TryAdd("code", statusCode switch
            {
                400 => isValidationError
                    ? Errors.Validation.Failed.Code
                    : "Http.BadRequest",

                401 => "Http.Unauthorized",
                403 => "Http.Forbidden",
                404 => "Http.NotFound",
                405 => "Http.MethodNotAllowed",
                429 => Errors.Common.RateLimited.Code,
                500 => Errors.Common.UnexpectedError.Code,
                _ => $"Http.{statusCode}"
            });

            problemDetails.Extensions["traceId"] =
                Activity.Current?.Id
                ?? context.HttpContext.TraceIdentifier;

            if (isValidationError &&
                problemDetails is not HttpValidationProblemDetails)
            {
                problemDetails.Extensions.TryAdd(
                    "errors",
                    new Dictionary<string, string[]>());
            }
        }
    }
}