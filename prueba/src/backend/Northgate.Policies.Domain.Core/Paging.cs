using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Domain.Core
{
    /// <summary>AC-06.3: page ≥ 1, 1 ≤ pageSize ≤ 50.</summary>
    internal static class Paging
    {
        public const int MaxPageSize = 50;

        public static void Validate(int page, int pageSize)
        {
            if (page < 1)
            {
                throw DomainErrors.Validation("page", "Page must be 1 or greater.");
            }

            if (pageSize < 1 || pageSize > MaxPageSize)
            {
                throw DomainErrors.Validation("pageSize", $"Page size must be between 1 and {MaxPageSize}.");
            }
        }
    }
}
