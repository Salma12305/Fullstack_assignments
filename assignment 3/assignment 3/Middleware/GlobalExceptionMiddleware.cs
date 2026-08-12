using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using assignment_2.Exceptions;

namespace assignment_2.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private  RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var problem = ex switch
                {
                    NotFoundException => new ProblemDetails
                    {
                        Status = (int)HttpStatusCode.NotFound,
                        Title = "Resource not found",
                        Detail = ex.Message
                    },
                    ConflictException => new ProblemDetails
                    {
                        Status = (int)HttpStatusCode.Conflict,
                        Title = "Conflict",
                        Detail = ex.Message
                    },
                    _ => new ProblemDetails
                    {
                        Status = (int)HttpStatusCode.InternalServerError,
                        Title = "An unexpected error occurred",
                        Detail = "Please try again later."
                    }
                };

                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = problem.Status ?? 500;

                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
        }
    }
}