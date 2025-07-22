using EducationalManagementSystem.Shared.Models;
using System.Net;
using System.Text.Json;

namespace EducationalManagementSystem.API.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
                await HandleExceptionAsync(context, ex, _logger);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context, Exception exception, ILogger<ErrorHandlingMiddleware> logger)
        {
            logger.LogError(exception, "An unexpected error occurred.");

            var response = context.Response;
            response.ContentType = "application/json";

            var apiResponse = new ApiResponse
            {
                Success = false,
                Message = "An unexpected error has occurred. Please contact support."
            };

            // In a real-world scenario, you might want to differentiate
            // exception types to return different status codes or messages.
            switch (exception)
            {
                // Add cases for custom application-specific exceptions if you have them
                // case ApplicationException e:
                //     response.StatusCode = (int)HttpStatusCode.BadRequest;
                //     apiResponse.Message = e.Message;
                //     break;
                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            apiResponse.StatusCode = response.StatusCode;
            apiResponse.Errors.Add(exception.Message); // For development, you might want more detail

            var result = JsonSerializer.Serialize(apiResponse);
            await response.WriteAsync(result);
        }
    }
}