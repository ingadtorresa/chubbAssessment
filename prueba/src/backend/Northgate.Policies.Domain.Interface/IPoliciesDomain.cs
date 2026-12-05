using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Domain.Interface
{
    public interface IPoliciesDomain
    {
        /// <summary>R05.</summary>
        Task<Policy> GetAsync(string policyNumber);

        /// <summary>R06.</summary>
        Task<PagedResult<Policy>> SearchAsync(string? search, PolicyStatus? status, int page, int pageSize);

        /// <summary>R03.</summary>
        Task<Policy> EndorseAsync(string policyNumber, decimal newInsuredValue, DateOnly effectiveDate, string reason, string agent);

        /// <summary>R04.</summary>
        Task<Policy> CancelAsync(string policyNumber, DateOnly effectiveDate, string reason, string agent);
    }
}
