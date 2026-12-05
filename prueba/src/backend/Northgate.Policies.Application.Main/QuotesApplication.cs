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
    public class QuotesApplication : IQuotesApplication
    {
        private readonly IQuotesDomain _quotesDomain;
        private readonly IMapper _mapper;
        private readonly IClock _clock;
        private readonly IValidator<CreateQuoteRequest> _createValidator;
        private readonly IValidator<ReviewQuoteRequest> _reviewValidator;

        public QuotesApplication(IQuotesDomain quotesDomain, IMapper mapper, IClock clock,
            IValidator<CreateQuoteRequest> createValidator, IValidator<ReviewQuoteRequest> reviewValidator)
        {
            _quotesDomain = quotesDomain;
            _mapper = mapper;
            _clock = clock;
            _createValidator = createValidator;
            _reviewValidator = reviewValidator;
        }

        public async Task<QuoteDto> CreateAsync(CreateQuoteRequest request, string agent)
        {
            await _createValidator.ValidateAndThrowAsync(request);

            var command = new CreateQuoteCommand(
                request.BusinessName!,
                RequestParsing.ParseEnum<BusinessType>(request.BusinessType, "businessType"),
                request.InsuredValue!.Value,
                request.StartDate!.Value,
                request.Jurisdiction!);

            return ToDto(await _quotesDomain.CreateAsync(command, agent));
        }

        public async Task<QuoteDto> GetAsync(string quoteNumber) => ToDto(await _quotesDomain.GetAsync(quoteNumber));

        public async Task<PagedResultDto<QuoteSummaryDto>> SearchAsync(string? search, string? status, int page, int pageSize)
        {
            var parsedStatus = RequestParsing.ParseOptionalEnum<QuoteStatus>(status, "status");
            var result = await _quotesDomain.SearchAsync(search, parsedStatus, page, pageSize);
            var now = _clock.UtcNow;

            return PagedMapper.ToDto(result, q => _mapper.Map<QuoteSummaryDto>(q) with { Status = q.GetStatus(now).ToString() });
        }

        public async Task<QuoteDto> ApproveAsync(string quoteNumber, ReviewQuoteRequest request, string agent)
        {
            await _reviewValidator.ValidateAndThrowAsync(request);
            return ToDto(await _quotesDomain.ApproveAsync(quoteNumber, request.Comment!, agent));
        }

        public async Task<QuoteDto> RejectAsync(string quoteNumber, ReviewQuoteRequest request, string agent)
        {
            await _reviewValidator.ValidateAndThrowAsync(request);
            return ToDto(await _quotesDomain.RejectAsync(quoteNumber, request.Comment!, agent));
        }

        public async Task<PolicyDetailDto> IssueAsync(string quoteNumber, string agent)
        {
            var policy = await _quotesDomain.IssueAsync(quoteNumber, agent);
            return _mapper.Map<PolicyDetailDto>(policy) with { Status = policy.GetStatus(_clock.UtcNow).ToString() };
        }

        private QuoteDto ToDto(Quote quote) =>
            _mapper.Map<QuoteDto>(quote) with { Status = quote.GetStatus(_clock.UtcNow).ToString() };
    }
}
