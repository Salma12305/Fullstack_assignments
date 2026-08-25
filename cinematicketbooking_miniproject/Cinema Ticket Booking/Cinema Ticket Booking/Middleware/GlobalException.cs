using Cinema_Ticket_Booking.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Cinema_Ticket_Booking.Middleware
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
            catch (MovieNotFoundException ex)
            {
                _logger.LogWarning(ex, "Movie not found.");
                await WriteProblemDetails(context, 404, "MovieNotFound", ex.Message);
            }
            catch (BookingNotFoundException ex)
            {
                _logger.LogWarning(ex, "Booking not found.");
                await WriteProblemDetails(context, 404, "BookingNotFound", ex.Message);
            }
            catch (ShowTimeNotFoundException ex)
            {
                _logger.LogWarning(ex, "ShowTime not found.");
                await WriteProblemDetails(context, 404, "ShowTimeNotFound", ex.Message);
            }
            catch (CustomerNotFoundException ex)
            {
                _logger.LogWarning(ex, "Customer not found.");
                await WriteProblemDetails(context, 404, "CustomerNotFound", ex.Message);
            }
            catch (AuditoriumNotFoundException ex)
            {
                _logger.LogWarning(ex, "Auditorium not found.");
                await WriteProblemDetails(context, 404, "AuditoriumNotFound", ex.Message);
            }
            catch (MovieAlreadyExistsException ex)
            {
                _logger.LogWarning(ex, "Movie already exists.");
                await WriteProblemDetails(context, 409, "MovieAlreadyExists", ex.Message);
            }
            catch (HasShowTimesException ex)
            {
                _logger.LogWarning(ex, "Deletion blocked: has showtimes.");
                await WriteProblemDetails(context, 409, "HasShowTimes", ex.Message);
            }
            catch (HasBookingExeception ex)
            {
                _logger.LogWarning(ex, "Deletion blocked: has bookings.");
                await WriteProblemDetails(context, 409, "HasBookings", ex.Message);
            }
            catch (InvalidBookingException ex)
            {
                _logger.LogWarning(ex, "Invalid booking.");
                await WriteProblemDetails(context, 400, "InvalidBooking", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception.");
                await WriteProblemDetails(context, 500, "InternalServerError", ex.Message);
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
                    Detail = detail,
                    Instance = ctx.Request.Path
                };

                await ctx.Response.WriteAsJsonAsync(problem);
            }
        }
    }

