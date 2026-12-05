using AutoMapper;
using FluentValidation;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;
using Northgate.Policies.Application.Main.Commons;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Interface;

namespace Northgate.Policies.Application.Main
{
    public class ReviewRuleApplication : IReviewRuleApplication
    {
        private readonly IReviewRuleDomain _reviewRuleDomain;
        private readonly IMapper _mapper;
        private readonly IValidator<ChangeReviewRuleRequest> _validator;

        public ReviewRuleApplication(IReviewRuleDomain reviewRuleDomain, IMapper mapper, IValidator<ChangeReviewRuleRequest> validator)
        {
            _reviewRuleDomain = reviewRuleDomain;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<ReviewRuleDto> GetCurrentAsync() => _mapper.Map<ReviewRuleDto>(await _reviewRuleDomain.GetCurrentAsync());

        public async Task<IReadOnlyList<ReviewRuleDto>> GetVersionsAsync() =>
            _mapper.Map<List<ReviewRuleDto>>(await _reviewRuleDomain.GetVersionsAsync());

        public async Task<ReviewRuleDto> ChangeAsync(ChangeReviewRuleRequest request, string agent)
        {
            await _validator.ValidateAndThrowAsync(request);

            var types = request.HighRiskBusinessTypes!
                .Select(t => RequestParsing.ParseEnum<BusinessType>(t, "highRiskBusinessTypes"))
                .ToList();

            var version = await _reviewRuleDomain.ChangeAsync(request.MaxInsuredValueWithoutReview!.Value, types,
                request.HighRiskMaxInsuredValueWithoutReview!.Value, request.Reason!, agent);
            return _mapper.Map<ReviewRuleDto>(version);
        }
    }
}
