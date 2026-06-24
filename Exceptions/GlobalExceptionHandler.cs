using Microsoft.AspNetCore.Diagnostics;

namespace MiaApi.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Non trovato"),
                BadRequestException => (StatusCodes.Status400BadRequest, "Richiesta non valida"),
                _ => (StatusCodes.Status500InternalServerError, "Errore interno")
            };

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(new
            {
                title,
                detail = exception.Message,
                status = statusCode
            }, cancellationToken);

            return true;
        }
    }
}
