using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Domain.Entity.Entities
{
    internal static class Guard
    {
        /// <summary>Required text, trimmed, with a maximum length. Returns the trimmed value.</summary>
        public static string Required(string? value, string field, int maxLength, int minLength = 1)
        {
            var trimmed = value?.Trim() ?? string.Empty;
            if (trimmed.Length < minLength || trimmed.Length > maxLength)
            {
                throw DomainErrors.Validation(field, minLength <= 1
                    ? $"{field} is required and must be at most {maxLength} characters."
                    : $"{field} must be between {minLength} and {maxLength} characters.");
            }

            return trimmed;
        }

        public static bool SameAgent(string a, string b) =>
            string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
