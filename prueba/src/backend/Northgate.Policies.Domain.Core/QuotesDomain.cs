using System.Globalization;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Domain.Entity.Errors;
using Northgate.Policies.Domain.Interface;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Domain.Core
{
    public class QuotesDomain : IQuotesDomain
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJurisdictionCatalog _jurisdictions;
        private readonly IClock _clock;

        public QuotesDomain(IUnitOfWork unitOfWork, IJurisdictionCatalog jurisdictions, IClock clock)
        {
            _unitOfWork = unitOfWork;
            _jurisdictions = jurisdictions;
            _clock = clock;
        }

        public async Task<Quote> CreateAsync(CreateQuoteCommand command, string agent)
        {
            var jurisdiction = _jurisdictions.Find(command.Jurisdiction)
                ?? throw DomainErrors.Validation("jurisdiction",
                    $"Jurisdiction must be one of: {string.Join(", ", _jurisdictions.All.Select(j => j.Code))}.");

            var rule = await _unitOfWork.ReviewRules.GetCurrentAsync();

            // Validate and price first; the number is taken only for a valid quote.
            var quote = Quote.Create(string.Empty, command.BusinessName, command.BusinessType, command.InsuredValue,
                command.StartDate, jurisdiction, agent, _clock.UtcNow, rule);

            var next = await _unitOfWork.Sequences.NextValueAsync(Sequences.Quote);
            quote.AssignNumber($"Q-{next.ToString("D6", CultureInfo.InvariantCulture)}");

            await _unitOfWork.Quotes.AddAsync(quote);
            await _unitOfWork.SaveChangesAsync();
            return quote;
        }

        public async Task<Quote> GetAsync(string quoteNumber) =>
            await _unitOfWork.Quotes.GetByNumberAsync(quoteNumber) ?? throw DomainErrors.QuoteNotFound(quoteNumber);

        public Task<PagedResult<Quote>> SearchAsync(string? search, QuoteStatus? status, int page, int pageSize)
        {
            Paging.Validate(page, pageSize);
            return _unitOfWork.Quotes.SearchAsync(search, status, _clock.UtcNow, page, pageSize);
        }

        public async Task<Quote> ApproveAsync(string quoteNumber, string comment, string agent)
        {
            var quote = await GetAsync(quoteNumber);
            quote.Approve(agent, comment, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync();
            return quote;
        }

        public async Task<Quote> RejectAsync(string quoteNumber, string comment, string agent)
        {
            var quote = await GetAsync(quoteNumber);
            quote.Reject(agent, comment, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync();
            return quote;
        }

        public async Task<Policy> IssueAsync(string quoteNumber, string agent)
        {
            var now = _clock.UtcNow;
            var quote = await GetAsync(quoteNumber);

            // Check the preconditions before taking a policy number.
            quote.EnsureCanBeIssued(now);

            var next = await _unitOfWork.Sequences.NextValueAsync(Sequences.Policy);
            var year = quote.Today(now).Year;
            var policyNumber = $"NGC-{year}-{next.ToString("D6", CultureInfo.InvariantCulture)}";

            var policy = Policy.IssueFrom(quote, policyNumber, agent, now);
            await _unitOfWork.Policies.AddAsync(policy);
            await _unitOfWork.SaveChangesAsync();
            return policy;
        }
    }
}
