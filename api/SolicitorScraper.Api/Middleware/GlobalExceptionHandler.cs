using Microsoft.AspNetCore.Diagnostics;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    private const string GenericErrorDetailMessage = "An unhandled exception has occurred.";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, GenericErrorDetailMessage);
        
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            Exception = exception, 
            HttpContext = httpContext, 
            ProblemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Title = "Internal Server Error", 
                Detail = GenericErrorDetailMessage
            }
        });
    }
}