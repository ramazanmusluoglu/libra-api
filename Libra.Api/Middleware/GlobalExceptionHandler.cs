using FluentValidation;
using Libra.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Middleware
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            (int statusCode, string title, string detail) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı", exception.Message),

                ValidationException => (StatusCodes.Status400BadRequest, "Doğrulama hatası", "Gönderilen bilgiler geçerli değil."),

                ConflictException or ConcurrentUpdateException => (StatusCodes.Status409Conflict, "Kayıt çakışması", exception.Message),

                ArgumentException => (StatusCodes.Status400BadRequest, "Geçersiz istek", exception.Message),

                UnauthorizedException => (StatusCodes.Status401Unauthorized, "Kimlik doğrulama başarısız", exception.Message),

                InvalidTokenException => (StatusCodes.Status400BadRequest, "Geçersiz token", exception.Message),

                _ => (StatusCodes.Status500InternalServerError, "Sunucu hatası", "Beklenmeyen bir hata oluştu.")

            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Beklenmeyen bir hata oluştu.");
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            if (exception is ValidationException validationException)
            {
                problemDetails.Extensions["errors"] = validationException.Errors.GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).Distinct().ToArray());
            }

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
