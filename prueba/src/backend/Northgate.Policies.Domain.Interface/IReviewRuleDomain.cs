using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;

namespace Northgate.Policies.Domain.Interface
{
    public interface IReviewRuleDomain
    {
        Task<ReviewRuleVersion> GetCurrentAsync();

        Task<IReadOnlyList<ReviewRuleVersion>> GetVersionsAsync();

        /// <summary>R07: creates a new version of the rule (append-only).</summary>
        Task<ReviewRuleVersion> ChangeAsync(
            decimal maxInsuredValueWithoutReview,
            IReadOnlyCollection<BusinessType> highRiskBusinessTypes,
            decimal highRiskMaxInsuredValueWithoutReview,
            string reason,
            string agent);
    }
}
