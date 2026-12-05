using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Interface;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Domain.Core
{
    public class ReviewRuleDomain : IReviewRuleDomain
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;

        public ReviewRuleDomain(IUnitOfWork unitOfWork, IClock clock)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
        }

        public Task<ReviewRuleVersion> GetCurrentAsync() => _unitOfWork.ReviewRules.GetCurrentAsync();

        public Task<IReadOnlyList<ReviewRuleVersion>> GetVersionsAsync() => _unitOfWork.ReviewRules.GetAllAsync();

        public async Task<ReviewRuleVersion> ChangeAsync(
            decimal maxInsuredValueWithoutReview,
            IReadOnlyCollection<BusinessType> highRiskBusinessTypes,
            decimal highRiskMaxInsuredValueWithoutReview,
            string reason,
            string agent)
        {
            if (highRiskBusinessTypes.Any(t => !Enum.IsDefined(t)))
            {
                throw DomainErrors.Validation("highRiskBusinessTypes", "Only Office, RetailShop, Restaurant or Workshop are allowed.");
            }

            var current = await _unitOfWork.ReviewRules.GetCurrentAsync();
            var next = current.CreateNextVersion(maxInsuredValueWithoutReview, highRiskBusinessTypes,
                highRiskMaxInsuredValueWithoutReview, agent, _clock.UtcNow, reason);

            await _unitOfWork.ReviewRules.AddAsync(next);
            await _unitOfWork.SaveChangesAsync();
            return next;
        }
    }
}
