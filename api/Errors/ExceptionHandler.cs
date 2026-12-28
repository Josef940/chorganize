using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chorganize.Api.Errors;

public class ExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<ExceptionHandler> _logger;

    public ExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<ExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = CreateProblemDetails(exception);
        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });
    }

    private ProblemDetails CreateProblemDetails(Exception exception)
    {
        if (exception is HttpException httpException)
        {
            return new ProblemDetails
            {
                Status = (int)httpException.StatusCode,
                Detail = httpException.Message
            };
        }

        // The server couldn't read the request, for example because it's too large.
        if (exception is BadHttpRequestException badRequestException)
        {
            return new ProblemDetails
            {
                Status = badRequestException.StatusCode,
                Detail = "The request couldn't be read."
            };
        }

        _logger.LogError(exception, "An unexpected error occurred.");

        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Detail = "Something went wrong. Please try again later."
        };
    }
}
