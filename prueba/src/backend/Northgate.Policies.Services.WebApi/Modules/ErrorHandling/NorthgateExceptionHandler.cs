using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Services.WebApi.Modules.ErrorHandling
{
    /// <summary>
    /// NFR2: turns every exception into one RFC 9457 ProblemDetails with a stable <c>code</c>.
    /// Controllers have no try/catch: business errors travel as <see cref="DomainException"/>.
    /// </summary>
    public sealed class NorthgateExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetails;
        private readonly ILogger<NorthgateExceptionHandler> _logger;

        public NorthgateExceptionHandler(IProblemDetailsService problemDetails, ILogger<NorthgateExceptionHandler> logger)
        {
            _problemDetails = problemDetails;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var problem = exception switch
            {
                ValidationException validation => FromValidation(validation),
                DomainException domain => FromDomain(domain),
                BadHttpRequestException badRequest => Problem(StatusCodes.Status400BadRequest, ErrorCodes.ValidationFailed,
                    "The request is malformed.", badRequest.Message),
                _ => null
            };

            if (problem is null)
            {
                _logger.LogError(exception, "Unexpected error processing {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
                problem = Problem(StatusCodes.Status500InternalServerError, ErrorCodes.InternalError,
                    "An unexpected error occurred.", "Report the traceId to support.");
            }
            else
            {
                _logger.LogInformation("Request rejected with {Code}: {Detail}", problem.Extensions["code"], problem.Detail);
            }

            httpContext.Response.StatusCode = problem.Status!.Value;
            return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
        }

        private static ProblemDetails FromDomain(DomainException exception)
        {
            var status = ErrorTypes.StatusFor(exception.Kind);
            if (exception.Field is null)
            {
                return Problem(status, exception.Code, exception.Title, exception.Message);
            }

            var errors = new Dictionary<string, string[]> { [exception.Field] = new[] { exception.Message } };
            return Validation(exception.Code, exception.Title, errors);
        }

        private static ProblemDetails FromValidation(ValidationException exception)
        {
            var errors = exception.Errors
                .GroupBy(e => ErrorTypes.FieldName(e.PropertyName))
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

            return Validation(ErrorCodes.ValidationFailed, "One or more validation errors occurred.", errors);
        }

        public static ValidationProblemDetails Validation(string code, string title, IDictionary<string, string[]> errors)
        {
            var problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = title,
                Type = ErrorTypes.For(code)
            };
            problem.Extensions["code"] = code;
            return problem;
        }

        private static ProblemDetails Problem(int status, string code, string title, string? detail)
        {
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Type = ErrorTypes.For(code)
            };
            problem.Extensions["code"] = code;
            return problem;
        }
    }
}
