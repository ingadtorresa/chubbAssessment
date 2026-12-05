using System.Text.RegularExpressions;
using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Services.WebApi.Modules.ErrorHandling
{
    internal static partial class ErrorTypes
    {
        private const string BaseUri = "https://northgate.example/errors/";

        /// <summary>QUOTE_EXPIRED → https://northgate.example/errors/quote-expired</summary>
        public static string For(string code) => BaseUri + code.ToLowerInvariant().Replace('_', '-');

        public static int StatusFor(DomainErrorKind kind) => kind switch
        {
            DomainErrorKind.Validation => StatusCodes.Status400BadRequest,
            DomainErrorKind.NotFound => StatusCodes.Status404NotFound,
            DomainErrorKind.Conflict => StatusCodes.Status409Conflict,
            DomainErrorKind.BusinessRule => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };

        /// <summary>Code for errors produced by the framework itself (unknown route, wrong method...).</summary>
        public static string CodeForStatus(int status) => status switch
        {
            400 => ErrorCodes.ValidationFailed,
            404 => "NOT_FOUND",
            405 => "METHOD_NOT_ALLOWED",
            415 => "UNSUPPORTED_MEDIA_TYPE",
            >= 500 => ErrorCodes.InternalError,
            _ => "HTTP_ERROR"
        };

        /// <summary>"$.startDate", "request.StartDate" or "StartDate" → "startDate".</summary>
        public static string FieldName(string key)
        {
            var name = PrefixRegex().Replace(key ?? string.Empty, string.Empty);
            if (string.IsNullOrEmpty(name))
            {
                return "body";
            }

            return char.ToLowerInvariant(name[0]) + name[1..];
        }

        [GeneratedRegex(@"^(\$\.?|request\.?)", RegexOptions.IgnoreCase)]
        private static partial Regex PrefixRegex();
    }
}
