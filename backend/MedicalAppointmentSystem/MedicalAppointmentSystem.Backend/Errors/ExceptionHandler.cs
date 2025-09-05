using MedicalAppointmentSystem.Backend.Errors.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MedicalAppointmentSystem.Backend.Errors;

public class ExceptionHandler(ILogger<ExceptionHandler> logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
{

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, exception.Message);

        ProblemDetails problemDetails = exception switch
        {
            NotFoundException notFoundException => new ProblemDetails { Detail = exception.Message, Title = notFoundException.Error, Status = StatusCodes.Status404NotFound },
            BadRequestException badRequestException => new ProblemDetails { Detail = exception.Message, Title = badRequestException.Error, Status = StatusCodes.Status400BadRequest },
          _ => new ProblemDetails { Detail = exception.Message }
        };

        httpContext.Response.StatusCode = problemDetails.Status ?? 500;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });
    }


}