using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Application.Main.Commons
{
    internal static class RequestParsing
    {
        /// <summary>Parses an enum by name (case-insensitive); numbers and unknown names are validation errors.</summary>
        public static TEnum ParseEnum<TEnum>(string? value, string field) where TEnum : struct, Enum
        {
            var text = value?.Trim() ?? string.Empty;
            if (text.Length > 0 && !char.IsDigit(text[0]) && Enum.TryParse<TEnum>(text, ignoreCase: true, out var parsed)
                && Enum.IsDefined(parsed))
            {
                return parsed;
            }

            throw DomainErrors.Validation(field, $"Must be one of: {string.Join(", ", Enum.GetNames<TEnum>())}.");
        }

        public static TEnum? ParseOptionalEnum<TEnum>(string? value, string field) where TEnum : struct, Enum =>
            string.IsNullOrWhiteSpace(value) ? null : ParseEnum<TEnum>(value, field);
    }
}
