using Library.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Library.Api.ErrorHandling;

/// <summary>
/// ერთადერთი ადგილი, სადაც ბიზნეს-გამონაკლისი HTTP სტატუს კოდად იქცევა.
/// ამის წყალობით კონტროლერებში try/catch არ გვჭირდება, ხოლო სერვისებმა HTTP-ზე არაფერი იციან.
/// </summary>
public sealed class AppExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<AppExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not AppException appException)
            return false;   // უცნობი შეცდომა → სტანდარტული 500 (დეტალები კლიენტს არ ეგზავნება)

        var (status, title) = appException switch
        {
            NotFoundException     => (StatusCodes.Status404NotFound,   "რესურსი ვერ მოიძებნა"),
            ConflictException     => (StatusCodes.Status409Conflict,   "კონფლიქტი არსებულ მონაცემთან"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "ბიზნეს-წესი დაირღვა"),
            _                     => (StatusCodes.Status400BadRequest, "მოთხოვნის შეცდომა")
        };

        logger.LogInformation("{ExceptionType}: {Message}", appException.GetType().Name, appException.Message);

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = status,
                Title = title,
                Detail = appException.Message
            }
        });
    }
}
