namespace Northgate.Policies.Infrastructure.Repository
{
    internal static class SearchPatterns
    {
        public const string Escape = "\\";

        /// <summary>"%text%" with LIKE wildcards in the user's text escaped.</summary>
        public static string Contains(string text) =>
            "%" + text.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
    }
}
