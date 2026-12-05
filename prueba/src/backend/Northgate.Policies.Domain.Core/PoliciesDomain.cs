using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Interface;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Domain.Core
{
    public class PoliciesDomain : IPoliciesDomain
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;

        public PoliciesDomain(IUnitOfWork unitOfWork, IClock clock)
        {
            _unitOfWork = unitOfWork;
            _clock = clock;
        }

        public async Task<Policy> GetAsync(string policyNumber) =>
            await _unitOfWork.Policies.GetByNumberAsync(policyNumber) ?? throw DomainErrors.PolicyNotFound(policyNumber);

        public Task<PagedResult<Policy>> SearchAsync(string? search, PolicyStatus? status, int page, int pageSize)
        {
            Paging.Validate(page, pageSize);
            return _unitOfWork.Policies.SearchAsync(search, status, _clock.UtcNow, page, pageSize);
        }

        public async Task<Policy> EndorseAsync(string policyNumber, decimal newInsuredValue, DateOnly effectiveDate,
            string reason, string agent)
        {
            var policy = await GetAsync(policyNumber);
            var rule = await _unitOfWork.ReviewRules.GetCurrentAsync();

            policy.Endorse(newInsuredValue, effectiveDate, reason, agent, _clock.UtcNow, rule);
            await _unitOfWork.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> CancelAsync(string policyNumber, DateOnly effectiveDate, string reason, string agent)
        {
            var policy = await GetAsync(policyNumber);

            policy.Cancel(effectiveDate, reason, agent, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync();
            return policy;
        }
    }
}
