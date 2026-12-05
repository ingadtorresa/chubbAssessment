using Northgate.Policies.Domain.Entity.Entities;

namespace Northgate.Policies.Infrastructure.Interface
{
    public interface IReviewRulesRepository
    {
        /// <summary>The version in force: the latest one.</summary>
        Task<ReviewRuleVersion> GetCurrentAsync();

        /// <summary>All versions, newest first.</summary>
        Task<IReadOnlyList<ReviewRuleVersion>> GetAllAsync();

        Task AddAsync(ReviewRuleVersion version);
    }
}
