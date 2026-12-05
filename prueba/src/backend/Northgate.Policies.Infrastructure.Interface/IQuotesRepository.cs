using Northgate.Policies.Domain.Entity.Entities;
using Northgate.Policies.Domain.Entity.Enums;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Infrastructure.Interface
{
    public interface IQuotesRepository
    {
        Task AddAsync(Quote quote);

        Task<Quote?> GetByNumberAsync(string quoteNumber);

        /// <summary>Partial, case-insensitive match on quote number or business name; newest first.</summary>
        Task<PagedResult<Quote>> SearchAsync(string? search, QuoteStatus? status, DateTime utcNow, int page, int pageSize);
    }
}
