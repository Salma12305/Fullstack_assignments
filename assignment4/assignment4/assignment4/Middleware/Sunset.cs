namespace assignment4.Middleware
{
    public class Sunset
    {
        private readonly RequestDelegate _next;
        public Sunset(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
        
            context.Response.OnStarting(() =>
            {
                if (context.Response.Headers.ContainsKey("api-deprecated-versions"))
                {
                    var sunsetDate = DateTime.UtcNow.AddYears(1).ToString("R"); // RFC 1123 format
                    context.Response.Headers["Sunset"] = sunsetDate;
                }
                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
