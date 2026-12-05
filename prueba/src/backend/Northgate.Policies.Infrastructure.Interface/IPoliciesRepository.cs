using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Infrastructure.Interface
{
    public interface IPoliciesRepository
    {
        Task AddAsync(Policy policy);

        /// <summary>Loads the policy with its versions and movements.</summary>
        Task<Policy?> GetByNumberAsync(string policyNumber);

        /// <summary>Partial, case-insensitive match on policy number or business name; newest first (R06).</summary>
        Task<PagedResult<Policy>> SearchAsync(string? search, PolicyStatus? status, DateTime utcNow, int page, int pageSize);
    }
}
