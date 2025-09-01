using System.Net;
using System.Text.Json;

namespace TaskManagment.Middlewares
{
    public class ErrorHandeling
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandeling> _logger;

        public ErrorHandeling(RequestDelegate next, ILogger<ErrorHandeling> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the request: {Path}", context.Request.Path);

                context.Response.ContentType = "application/json";

                var statusCode = ex switch
                {
                    ArgumentNullException => HttpStatusCode.BadRequest,
                    ArgumentException => HttpStatusCode.BadRequest,
                    KeyNotFoundException => HttpStatusCode.NotFound,
                    InvalidOperationException => HttpStatusCode.BadRequest,
                    _ => HttpStatusCode.InternalServerError
                };

                context.Response.StatusCode = (int)statusCode;

                var result = JsonSerializer.Serialize(new
                {
                    error = ex.Message,
                    status = context.Response.StatusCode
                });

                await context.Response.WriteAsync(result);
            }
        }
    }
}
