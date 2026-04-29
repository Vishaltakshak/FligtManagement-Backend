using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FinalProjectFlightManagement.Shared.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            var ex = context.Exception;
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

            var (status, message) = ex switch
            {
                KeyNotFoundException        => (StatusCodes.Status404NotFound,           ex.Message),
                UnauthorizedAccessException => (StatusCodes.Status403Forbidden,          ex.Message),
                InvalidOperationException   => (StatusCodes.Status400BadRequest,         ex.Message),
                ArgumentException           => (StatusCodes.Status400BadRequest,         ex.Message),
                _                           => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            context.Result = new ObjectResult(ApiResponse<object>.Fail(message))
            {
                StatusCode = status
            };

            context.ExceptionHandled = true;
        }
    }
}