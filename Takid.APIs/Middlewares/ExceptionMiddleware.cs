using System.Net;
using System.Text.Json;
using Takid.APIs.Errors;

namespace Takid.APIs.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = _env.IsDevelopment()
                ? new ApiExceptionResponse(500, ex.Message, ex.StackTrace?.ToString())
                : new ApiExceptionResponse(500);

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(response, options);
            await context.Response.WriteAsync(json);
        }
    }
}

public class ApiExceptionResponse : ApiResponse
{
    public string? Details { get; set; }

    public ApiExceptionResponse(int statusCode, string? message = null, string? details = null)
        : base(statusCode, message)
        => Details = details;
}
