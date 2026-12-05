using Microsoft.EntityFrameworkCore;
using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Infrastructure.Data;
using Northgate.Policies.Infrastructure.Interface;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Infrastructure.Repository
{
    public class QuotesRepository : IQuotesRepository
    {
        private readonly NorthgateDbContext _context;

        public QuotesRepository(NorthgateDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Quote quote) => await _context.Quotes.AddAsync(quote);

        public Task<Quote?> GetByNumberAsync(string quoteNumber) =>
            _context.Quotes.FirstOrDefaultAsync(q => q.QuoteNumber == quoteNumber.Trim().ToUpper());

        public async Task<PagedResult<Quote>> SearchAsync(string? search, QuoteStatus? status, DateTime utcNow, int page, int pageSize)
        {
            var query = _context.Quotes.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = SearchPatterns.Contains(search);
                query = query.Where(q =>
                    EF.Functions.Like(q.QuoteNumber, pattern, SearchPatterns.Escape) ||
                    EF.Functions.Like(q.BusinessName, pattern, SearchPatterns.Escape));
            }

            // Same order of evaluation as Quote.GetStatus (requirements.md §2).
            query = status switch
            {
                QuoteStatus.Issued => query.Where(q => q.PolicyNumber != null),
                QuoteStatus.Rejected => query.Where(q => q.PolicyNumber == null && q.ReviewDecision == ReviewDecision.Rejected),
                QuoteStatus.Expired => query.Where(q => q.PolicyNumber == null && q.ReviewDecision != ReviewDecision.Rejected
                    && q.ExpiresAtUtc <= utcNow),
                QuoteStatus.PendingReview => query.Where(q => q.PolicyNumber == null && q.RequiresReview && q.ReviewDecision == null
                    && q.ExpiresAtUtc > utcNow),
                QuoteStatus.ReadyToIssue => query.Where(q => q.PolicyNumber == null && q.ExpiresAtUtc > utcNow
                    && (!q.RequiresReview || q.ReviewDecision == ReviewDecision.Approved)),
                _ => query
            };

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(q => q.CreatedAtUtc).ThenByDescending(q => q.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Quote>(items, page, pageSize, total);
        }
    }
}
