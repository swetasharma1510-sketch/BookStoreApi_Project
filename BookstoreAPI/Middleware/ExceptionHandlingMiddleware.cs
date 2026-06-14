using BookstoreAPI.Models.DTOs;
using System.Text.Json;

namespace BookstoreAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next   = next;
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // FIX: UnauthorizedAccessException → 401 (not 403)
        var (statusCode, message) = exception switch
        {
            KeyNotFoundException        => (StatusCodes.Status404NotFound,           exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized,        exception.Message),
            InvalidOperationException   => (StatusCodes.Status400BadRequest,          exception.Message),
            ArgumentException           => (StatusCodes.Status400BadRequest,          exception.Message),
            _                           => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = statusCode;

        var response = new ApiResponse<object>(false, message, null);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
