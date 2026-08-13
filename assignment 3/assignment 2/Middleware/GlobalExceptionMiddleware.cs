using assignment_2.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace assignment_2.Middleware
{
    public class GlobalException
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalException> _logger;

        public GlobalException(RequestDelegate next, ILogger<GlobalException> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException notFoundException)
            {
                _logger.LogWarning(notFoundException, "Resource not found");
                await WriteProblemDetails(context, 404, "Not Found", notFoundException.Message);
            }
            catch (ConflictException conflictException)
            {
                _logger.LogWarning(conflictException, "Conflict");
                await WriteProblemDetails(context, 409, "Conflict", conflictException.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Unhandled exception");
                await WriteProblemDetails(context, 500, "Internal Server Error", "An unexpected error occurred.");
            }
        }

        public async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
        {
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/problem+json";
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            };

            await ctx.Response.WriteAsJsonAsync(problem);
        }
    }
}