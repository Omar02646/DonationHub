using DonationHub.Api.Extensions;
using DonationHub.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace DonationHub.Api.ExceptionHandling
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var problemDetails = Errors.Common.UnexpectedError
                .ToProblemDetails(httpContext);

            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                problemDetails.Extensions["traceId"]);

            httpContext.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }
    }
}