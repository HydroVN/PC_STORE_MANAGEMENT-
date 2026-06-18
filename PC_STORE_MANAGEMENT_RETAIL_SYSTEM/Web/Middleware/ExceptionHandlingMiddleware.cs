using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Exceptions;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Web.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred in the request pipeline: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var isApi = context.Request.Path.StartsWithSegments("/api");

            var statusCode = exception switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                StockException => StatusCodes.Status400BadRequest,
                DuplicateSerialException => StatusCodes.Status400BadRequest,
                ConcurrencyException => StatusCodes.Status409Conflict,
                InvalidOperationException => StatusCodes.Status400BadRequest,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status500InternalServerError
            };

            context.Response.StatusCode = statusCode;

            if (isApi)
            {
                context.Response.ContentType = "application/json";
                var response = new
                {
                    status = statusCode,
                    error = exception.GetType().Name,
                    message = exception.Message,
                    timestamp = DateTime.UtcNow
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            else
            {
                // MVC: Redirect to local error page or carry error in TempData and redirect
                // To keep it simple and friendly, let's redirect to `/Home/Error` and pass details or write directly
                if (statusCode == StatusCodes.Status401Unauthorized)
                {
                    context.Response.Redirect("/Auth/Login");
                }
                else
                {
                    // Store error in session or query string for rendering
                    context.Response.Redirect($"/Home/Error?statusCode={statusCode}&message={Uri.EscapeDataString(exception.Message)}");
                }
                await Task.CompletedTask;
            }
        }
    }
}
