using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Northgate.Policies.Services.WebApi.Modules.ErrorHandling
{
    public static class ErrorHandlingExtensions
    {
        public static IServiceCollection AddErrorHandling(this IServiceCollection services)
        {
            services.AddExceptionHandler<NorthgateExceptionHandler>();
            services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            {
                var problem = context.ProblemDetails;
                var status = problem.Status ?? context.HttpContext.Response.StatusCode;

                // Every error carries a code and a traceId, including those produced by the framework (NFR2).
                if (!problem.Extensions.ContainsKey("code"))
                {
                    var code = ErrorTypes.CodeForStatus(status);
                    problem.Extensions["code"] = code;
                    problem.Type = ErrorTypes.For(code);
                }

                problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
            });

            // Malformed JSON or values that cannot be converted (e.g. "startDate": "abc") use the same format.
            services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(e => e.Value is { Errors.Count: > 0 })
                    .GroupBy(e => ErrorTypes.FieldName(e.Key))
                    .ToDictionary(
                        g => g.Key,
                        g => g.SelectMany(e => e.Value!.Errors)
                              .Select(e => FriendlyMessage(e.ErrorMessage))
                              .Distinct()
                              .ToArray());

                // "The request field is required." only adds noise when a field could not be read.
                if (errors.Count > 1)
                {
                    errors.Remove("body");
                }

                var problem = NorthgateExceptionHandler.Validation(
                    Domain.Entity.Errors.ErrorCodes.ValidationFailed, "One or more validation errors occurred.", errors);
                problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

                return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
            });

            return services;
        }

        /// <summary>Hides framework internals (type names, JSON paths) from the agent.</summary>
        private static string FriendlyMessage(string message) =>
            string.IsNullOrEmpty(message) || message.Contains("could not be converted", StringComparison.OrdinalIgnoreCase)
                ? "The value is not valid."
                : message;
    }
}
