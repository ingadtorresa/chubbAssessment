using AutoMapper;
using FluentValidation;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Application.Main.Commons;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Application.Main
{
    public class PoliciesApplication : IPoliciesApplication
    {
        private readonly IPoliciesDomain _policiesDomain;
        private readonly IMapper _mapper;
        private readonly IClock _clock;
        private readonly IValidator<EndorsePolicyRequest> _endorseValidator;
        private readonly IValidator<CancelPolicyRequest> _cancelValidator;

        public PoliciesApplication(IPoliciesDomain policiesDomain, IMapper mapper, IClock clock,
            IValidator<EndorsePolicyRequest> endorseValidator, IValidator<CancelPolicyRequest> cancelValidator)
        {
            _policiesDomain = policiesDomain;
            _mapper = mapper;
            _clock = clock;
            _endorseValidator = endorseValidator;
            _cancelValidator = cancelValidator;
        }

        public async Task<PolicyDetailDto> GetAsync(string policyNumber) => ToDto(await _policiesDomain.GetAsync(policyNumber));

        public async Task<PagedResultDto<PolicySummaryDto>> SearchAsync(string? search, string? status, int page, int pageSize)
        {
            var parsedStatus = RequestParsing.ParseOptionalEnum<PolicyStatus>(status, "status");
            var result = await _policiesDomain.SearchAsync(search, parsedStatus, page, pageSize);
            var now = _clock.UtcNow;

            return PagedMapper.ToDto(result, p => _mapper.Map<PolicySummaryDto>(p) with { Status = p.GetStatus(now).ToString() });
        }

        public async Task<PolicyDetailDto> EndorseAsync(string policyNumber, EndorsePolicyRequest request, string agent)
        {
            await _endorseValidator.ValidateAndThrowAsync(request);
            var policy = await _policiesDomain.EndorseAsync(policyNumber, request.NewInsuredValue!.Value,
                request.EffectiveDate!.Value, request.Reason!, agent);
            return ToDto(policy);
        }

        public async Task<PolicyDetailDto> CancelAsync(string policyNumber, CancelPolicyRequest request, string agent)
        {
            await _cancelValidator.ValidateAndThrowAsync(request);
            var policy = await _policiesDomain.CancelAsync(policyNumber, request.EffectiveDate!.Value, request.Reason!, agent);
            return ToDto(policy);
        }

        private PolicyDetailDto ToDto(Policy policy) =>
            _mapper.Map<PolicyDetailDto>(policy) with { Status = policy.GetStatus(_clock.UtcNow).ToString() };
    }
}
